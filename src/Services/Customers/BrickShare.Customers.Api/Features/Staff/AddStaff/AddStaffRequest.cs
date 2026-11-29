using BrickShare.Customers.Domain;

namespace BrickShare.Customers.Api.Features.Staff.AddStaff;

public sealed record AddStaffRequest(string? Email, StaffRole Role);