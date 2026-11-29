using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrickShare.Customers.Api.Tests;

public sealed class GraphStub : HttpMessageHandler
{
    private readonly Dictionary<(string Method, string Path), (HttpStatusCode Status, string Json)> _responses = [];

    public List<CapturedRequest> Requests { get; } = [];

    public GraphStub Respond(HttpMethod method, string path, HttpStatusCode status, string json = "{}")
    {
        _responses[(method.Method, path)] = (status, json);

        return this;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        var path = request.RequestUri!.AbsolutePath;

        Requests.Add(new CapturedRequest(request.Method.Method, path, request.RequestUri.Query, body));

        if (!_responses.TryGetValue((request.Method.Method, path), out var response))
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }

        return new HttpResponseMessage(response.Status)
        {
            Content = new StringContent(response.Json, Encoding.UTF8, "application/json"),
        };
    }

    public sealed record CapturedRequest(string Method, string Path, string Query, string Body);
}