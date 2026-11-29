using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

using AwesomeAssertions;

using BrickShare.Customers.Api.Infrastructure.Staff;
using BrickShare.Customers.Domain;

using Microsoft.Graph;
using Microsoft.Kiota.Abstractions.Authentication;

using Xunit;

namespace BrickShare.Customers.Api.Tests;

public sealed class GraphStaffDirectoryTests
{
    private static readonly Guid UserId = Guid.Parse("00000000-0000-0000-0000-0000000000e1");
    private static readonly Guid ApiServicePrincipalId = Guid.Parse("00000000-0000-0000-0000-0000000000d1");
    private static readonly Guid AdminRoleId = Guid.Parse("00000000-0000-0000-0000-0000000000f1");
    private static readonly Guid EmployeeRoleId = Guid.Parse("00000000-0000-0000-0000-0000000000f2");

    [Fact]
    public async Task Assign_role_posts_an_app_role_assignment_for_the_user()
    {
        var graph = new GraphStub().Respond(HttpMethod.Post, $"/v1.0/users/{UserId}/appRoleAssignments", HttpStatusCode.Created);
        var directory = CreateDirectory(graph);

        await directory.AssignRoleAsync(UserId.ToString(), StaffRole.Admin, TestContext.Current.CancellationToken);

        var request = graph.Requests.Should().ContainSingle().Which;
        request.Method.Should().Be("POST");

        var body = JsonDocument.Parse(request.Body).RootElement;
        body.GetProperty("principalId").GetString().Should().Be(UserId.ToString());
        body.GetProperty("resourceId").GetString().Should().Be(ApiServicePrincipalId.ToString());
        body.GetProperty("appRoleId").GetString().Should().Be(AdminRoleId.ToString());
    }

    [Fact]
    public async Task Find_by_email_returns_the_matching_user()
    {
        var graph = new GraphStub().Respond(
            HttpMethod.Get,
            "/v1.0/users",
            HttpStatusCode.OK,
            $$"""{"value":[{"id":"{{UserId}}","mail":"ada@example.test","displayName":"Ada Lovelace"}]}""");

        var user = await CreateDirectory(graph).FindByEmailAsync("ada@example.test", TestContext.Current.CancellationToken);

        user.Should().Be(new DirectoryUser(UserId.ToString(), "ada@example.test", "Ada Lovelace"));
    }

    [Fact]
    public async Task Find_by_email_returns_null_when_no_user_matches()
    {
        var graph = new GraphStub().Respond(HttpMethod.Get, "/v1.0/users", HttpStatusCode.OK, """{"value":[]}""");

        var user = await CreateDirectory(graph).FindByEmailAsync("nobody@example.test", TestContext.Current.CancellationToken);

        user.Should().BeNull();
    }

    [Fact]
    public async Task Find_by_email_quotes_a_single_quote_in_the_filter()
    {
        var graph = new GraphStub().Respond(HttpMethod.Get, "/v1.0/users", HttpStatusCode.OK, """{"value":[]}""");

        await CreateDirectory(graph).FindByEmailAsync("ada'lovelace@example.test", TestContext.Current.CancellationToken);

        var query = Uri.UnescapeDataString(graph.Requests.Should().ContainSingle().Which.Query);
        query.Should().Contain("mail eq 'ada''lovelace@example.test'");
    }

    private static GraphStaffDirectory CreateDirectory(GraphStub graph) =>
        new(
            new GraphServiceClient(new HttpClient(graph), new AnonymousAuthenticationProvider(), "https://graph.microsoft.com/v1.0"),
            new StaffDirectoryOptions(ApiServicePrincipalId, AdminRoleId, EmployeeRoleId));
}