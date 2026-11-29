using System;
using System.Threading;
using System.Threading.Tasks;

using BrickShare.Customers.Domain;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace BrickShare.Customers.Api.Features.Staff.ChangeRole;

public static class ChangeStaffRole
{
    public static void MapChangeStaffRole(this RouteGroupBuilder staff) =>
        staff.MapPut("/{id:guid}/role", Handle);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id,
        ChangeStaffRoleRequest request,
        IStaffDirectory directory,
        CancellationToken cancellationToken)
    {
        var userId = id.ToString();
        var currentRole = await directory.FindRoleAsync(userId, cancellationToken);

        if (currentRole is not { } current)
        {
            return StaffProblems.StaffNotFound(id);
        }

        if (current == request.Role)
        {
            return TypedResults.NoContent();
        }

        await directory.AssignRoleAsync(userId, request.Role, cancellationToken);
        await directory.RemoveRoleAsync(userId, current, cancellationToken);

        return TypedResults.NoContent();
    }
}