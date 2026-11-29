using BrickShare.Auth;
using BrickShare.Customers.Api.Features.Staff.AddStaff;
using BrickShare.Customers.Api.Features.Staff.ChangeRole;
using BrickShare.Customers.Api.Features.Staff.ListStaff;
using BrickShare.Customers.Api.Features.Staff.RemoveStaff;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace BrickShare.Customers.Api.Features.Staff;

public static class StaffEndpoints
{
    public static void MapStaffEndpoints(this IEndpointRouteBuilder app)
    {
        var staff = app.MapGroup("/staff")
            .RequireAuthorization(Policies.AdminOnly);

        staff.MapListStaff();
        staff.MapAddStaff();
        staff.MapChangeStaffRole();
        staff.MapRemoveStaff();
    }
}