using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrickShare.Customers.Domain;

public interface IStaffDirectory
{
    Task<DirectoryUser?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    Task<IReadOnlyList<StaffMember>> ListStaffAsync(CancellationToken cancellationToken);

    Task<StaffRole?> FindRoleAsync(string userId, CancellationToken cancellationToken);

    Task AssignRoleAsync(string userId, StaffRole role, CancellationToken cancellationToken);

    Task RemoveRoleAsync(string userId, StaffRole role, CancellationToken cancellationToken);
}