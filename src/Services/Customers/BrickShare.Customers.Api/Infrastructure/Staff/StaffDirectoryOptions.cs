using System;

namespace BrickShare.Customers.Api.Infrastructure.Staff;

public sealed record StaffDirectoryOptions(Guid ApiServicePrincipalId, Guid AdminRoleId, Guid EmployeeRoleId);