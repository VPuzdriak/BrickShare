using System.Threading;
using System.Threading.Tasks;

using BrickShare.Customers.Domain;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace BrickShare.Customers.Api.Features.Staff.AddStaff;

public static class AddStaff
{
    public static void MapAddStaff(this RouteGroupBuilder staff) =>
        staff.MapPost("/", Handle);

    private static async Task<Results<Created<StaffMemberResponse>, ProblemHttpResult>> Handle(
        AddStaffRequest request,
        IStaffDirectory directory,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return StaffProblems.EmailRequired();
        }

        var user = await directory.FindByEmailAsync(request.Email.Trim(), cancellationToken);

        if (user is null)
        {
            return StaffProblems.UserNotFound(request.Email);
        }

        if (await directory.FindRoleAsync(user.Id, cancellationToken) is not null)
        {
            return StaffProblems.RoleAlreadyAssigned();
        }

        await directory.AssignRoleAsync(user.Id, request.Role, cancellationToken);

        return TypedResults.Created(
            $"/staff/{user.Id}",
            new StaffMemberResponse(user.Id, user.DisplayName, request.Role));
    }
}