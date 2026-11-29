using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using BrickShare.Customers.Domain;

using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace BrickShare.Customers.Api.Infrastructure.Staff;

public sealed class GraphStaffDirectory(GraphServiceClient graph, StaffDirectoryOptions options) : IStaffDirectory
{
    public async Task<DirectoryUser?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var address = email.Replace("'", "''", StringComparison.Ordinal);

        var response = await graph.Users.GetAsync(
            request =>
            {
                request.QueryParameters.Filter = $"mail eq '{address}'";
            },
            cancellationToken);

        var user = response?.Value?.FirstOrDefault();

        if (user?.Id is not { } id)
        {
            return null;
        }

        return new DirectoryUser(id, user.Mail ?? string.Empty, user.DisplayName ?? string.Empty);
    }

    public async Task AssignRoleAsync(string userId, StaffRole role, CancellationToken cancellationToken)
    {
        var assignment = new AppRoleAssignment
        {
            PrincipalId = Guid.Parse(userId),
            ResourceId = options.ApiServicePrincipalId,
            AppRoleId = RoleId(role),
        };

        await graph.Users[userId].AppRoleAssignments.PostAsync(assignment, cancellationToken: cancellationToken);
    }

    private Guid RoleId(StaffRole role) => role switch
    {
        StaffRole.Admin => options.AdminRoleId,
        StaffRole.Employee => options.EmployeeRoleId,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null),
    };
}