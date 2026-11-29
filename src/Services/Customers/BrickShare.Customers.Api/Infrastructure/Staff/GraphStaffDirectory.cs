using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

using BrickShare.Customers.Domain;

using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Models.ODataErrors;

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

    public async Task<IReadOnlyList<StaffMember>> ListStaffAsync(CancellationToken cancellationToken)
    {
        var response = await graph.ServicePrincipals[options.ApiServicePrincipalId.ToString()]
            .AppRoleAssignedTo
            .GetAsync(cancellationToken: cancellationToken);

        var staff = new List<StaffMember>();

        foreach (var assignment in response?.Value ?? [])
        {
            if (assignment.PrincipalId is { } principalId && RoleOf(assignment.AppRoleId) is { } role)
            {
                staff.Add(new StaffMember(principalId.ToString(), assignment.PrincipalDisplayName ?? string.Empty, role));
            }
        }

        return staff;
    }

    public async Task<StaffRole?> FindRoleAsync(string userId, CancellationToken cancellationToken)
    {
        var assignments = await ApiAssignmentsAsync(userId, cancellationToken);

        return assignments
            .Select(assignment => RoleOf(assignment.AppRoleId))
            .FirstOrDefault(role => role is not null);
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

    public async Task RemoveRoleAsync(string userId, StaffRole role, CancellationToken cancellationToken)
    {
        var roleId = RoleId(role);
        var assignments = await ApiAssignmentsAsync(userId, cancellationToken);

        if (assignments.FirstOrDefault(assignment => assignment.AppRoleId == roleId)?.Id is not { } assignmentId)
        {
            return;
        }

        await graph.Users[userId].AppRoleAssignments[assignmentId]
            .DeleteAsync(cancellationToken: cancellationToken);
    }

    private async Task<List<AppRoleAssignment>> ApiAssignmentsAsync(string userId, CancellationToken cancellationToken)
    {
        try
        {
            var response = await graph.Users[userId].AppRoleAssignments.GetAsync(cancellationToken: cancellationToken);

            return (response?.Value ?? [])
                .Where(assignment => assignment.ResourceId == options.ApiServicePrincipalId)
                .ToList();
        }
        catch (ODataError error) when (error.ResponseStatusCode == (int)HttpStatusCode.NotFound)
        {
            return [];
        }
    }

    private StaffRole? RoleOf(Guid? appRoleId)
    {
        if (appRoleId == options.AdminRoleId)
        {
            return StaffRole.Admin;
        }

        if (appRoleId == options.EmployeeRoleId)
        {
            return StaffRole.Employee;
        }

        return null;
    }

    private Guid RoleId(StaffRole role) => role switch
    {
        StaffRole.Admin => options.AdminRoleId,
        StaffRole.Employee => options.EmployeeRoleId,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null),
    };
}