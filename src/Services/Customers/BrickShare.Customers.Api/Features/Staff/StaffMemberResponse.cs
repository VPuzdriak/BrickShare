using BrickShare.Customers.Domain;

namespace BrickShare.Customers.Api.Features.Staff;

public sealed record StaffMemberResponse(string Id, string DisplayName, StaffRole Role)
{
    public static StaffMemberResponse Map(StaffMember member) =>
        new(member.Id, member.DisplayName, member.Role);
}