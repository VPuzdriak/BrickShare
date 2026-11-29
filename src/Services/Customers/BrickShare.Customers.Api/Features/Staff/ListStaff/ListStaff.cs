using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using BrickShare.Customers.Domain;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace BrickShare.Customers.Api.Features.Staff.ListStaff;

public static class ListStaff
{
    public static void MapListStaff(this RouteGroupBuilder staff) =>
        staff.MapGet("/", Handle);

    private static async Task<Ok<List<StaffMemberResponse>>> Handle(
        IStaffDirectory directory,
        CancellationToken cancellationToken)
    {
        var members = await directory.ListStaffAsync(cancellationToken);

        return TypedResults.Ok(members.Select(StaffMemberResponse.Map).ToList());
    }
}