using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

using AwesomeAssertions;

using BrickShare.Customers.Domain;

using Xunit;

namespace BrickShare.Customers.Api.Tests;

public sealed class StaffEndpointTests(CustomerApiFactory factory) : IClassFixture<CustomerApiFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    [Fact]
    public async Task Admin_lists_staff_with_their_roles()
    {
        var staffId = Guid.CreateVersion7().ToString();
        factory.Staff
            .WithUser(staffId, NewEmail(), "Ada Lovelace")
            .WithRole(staffId, StaffRole.Employee);
        using var client = factory.CreateClient();

        using var response = await Send(client, HttpMethod.Get, "/staff", CustomerTestTokens.Staff("Admin"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var staff = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        var members = staff.EnumerateArray().ToList();

        members.Should().Contain(member =>
            member.GetProperty("id").GetString() == staffId
            && member.GetProperty("displayName").GetString() == "Ada Lovelace"
            && member.GetProperty("role").GetString() == "Employee");
    }

    [Fact]
    public async Task Employee_cannot_list_staff()
    {
        using var client = factory.CreateClient();

        using var response = await Send(client, HttpMethod.Get, "/staff", CustomerTestTokens.Staff("Employee"));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Admin_adds_an_employee_and_gets_201_with_the_location()
    {
        var userId = Guid.CreateVersion7().ToString();
        var email = NewEmail();
        factory.Staff.WithUser(userId, email, "Grace Hopper");
        using var client = factory.CreateClient();

        using var response = await Send(
            client,
            HttpMethod.Post,
            "/staff",
            CustomerTestTokens.Staff("Admin"),
            new { Email = email, Role = StaffRole.Employee });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location!.OriginalString.Should().Be($"/staff/{userId}");
        (await factory.Staff.FindRoleAsync(userId, TestContext.Current.CancellationToken)).Should().Be(StaffRole.Employee);
    }

    [Fact]
    public async Task Add_staff_returns_404_problem_details_when_no_user_has_the_email()
    {
        using var client = factory.CreateClient();

        using var response = await Send(
            client,
            HttpMethod.Post,
            "/staff",
            CustomerTestTokens.Staff("Admin"),
            new { Email = NewEmail(), Role = StaffRole.Employee });

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task Add_staff_returns_409_problem_details_when_the_user_already_has_a_role()
    {
        var userId = Guid.CreateVersion7().ToString();
        var email = NewEmail();
        factory.Staff.WithUser(userId, email, "Alan Turing").WithRole(userId, StaffRole.Admin);
        using var client = factory.CreateClient();

        using var response = await Send(
            client,
            HttpMethod.Post,
            "/staff",
            CustomerTestTokens.Staff("Admin"),
            new { Email = email, Role = StaffRole.Employee });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task Add_staff_returns_400_problem_details_for_a_blank_email()
    {
        using var client = factory.CreateClient();

        using var response = await Send(
            client,
            HttpMethod.Post,
            "/staff",
            CustomerTestTokens.Staff("Admin"),
            new { Email = "   ", Role = StaffRole.Employee });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task Employee_cannot_add_staff()
    {
        using var client = factory.CreateClient();

        using var response = await Send(
            client,
            HttpMethod.Post,
            "/staff",
            CustomerTestTokens.Staff("Employee"),
            new { Email = NewEmail(), Role = StaffRole.Employee });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Admin_changes_a_staff_role_and_gets_204()
    {
        var userId = Guid.CreateVersion7().ToString();
        factory.Staff.WithUser(userId, NewEmail(), "Katherine Johnson").WithRole(userId, StaffRole.Employee);
        using var client = factory.CreateClient();

        using var response = await Send(
            client,
            HttpMethod.Put,
            $"/staff/{userId}/role",
            CustomerTestTokens.Staff("Admin"),
            new { Role = StaffRole.Admin });

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await factory.Staff.FindRoleAsync(userId, TestContext.Current.CancellationToken)).Should().Be(StaffRole.Admin);
    }

    [Fact]
    public async Task Change_role_returns_404_problem_details_for_an_unknown_staff_id()
    {
        using var client = factory.CreateClient();

        using var response = await Send(
            client,
            HttpMethod.Put,
            $"/staff/{Guid.CreateVersion7()}/role",
            CustomerTestTokens.Staff("Admin"),
            new { Role = StaffRole.Admin });

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task Admin_removes_a_staff_role_and_gets_204()
    {
        var userId = Guid.CreateVersion7().ToString();
        factory.Staff.WithUser(userId, NewEmail(), "Margaret Hamilton").WithRole(userId, StaffRole.Employee);
        using var client = factory.CreateClient();

        using var response = await Send(
            client,
            HttpMethod.Delete,
            $"/staff/{userId}",
            CustomerTestTokens.Staff("Admin"));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await factory.Staff.FindRoleAsync(userId, TestContext.Current.CancellationToken)).Should().BeNull();
    }

    [Fact]
    public async Task Remove_returns_404_problem_details_for_an_unknown_staff_id()
    {
        using var client = factory.CreateClient();

        using var response = await Send(
            client,
            HttpMethod.Delete,
            $"/staff/{Guid.CreateVersion7()}",
            CustomerTestTokens.Staff("Admin"));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }

    private static string NewEmail() => $"{Guid.CreateVersion7():N}@example.test";

    private static async Task<HttpResponseMessage> Send(HttpClient client, HttpMethod method, string path, string token, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path)
        {
            Content = body is null ? null : JsonContent.Create(body, options: JsonOptions),
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await client.SendAsync(request, TestContext.Current.CancellationToken);
    }
}