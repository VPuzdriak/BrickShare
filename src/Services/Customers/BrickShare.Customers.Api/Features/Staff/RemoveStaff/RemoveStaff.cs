using System;
using System.Threading;
using System.Threading.Tasks;

using BrickShare.Customers.Domain;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace BrickShare.Customers.Api.Features.Staff.RemoveStaff;

public static class RemoveStaff
{
    public static void MapRemoveStaff(this RouteGroupBuilder staff) =>
        staff.MapDelete("/{id:guid}", Handle);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id,
        IStaffDirectory directory,
        CancellationToken cancellationToken)
    {
        var userId = id.ToString();
        var currentRole = await directory.FindRoleAsync(userId, cancellationToken);

        if (currentRole is not { } role)
        {
            return StaffProblems.StaffNotFound(id);
        }

        await directory.RemoveRoleAsync(userId, role, cancellationToken);

        return TypedResults.NoContent();
    }
}