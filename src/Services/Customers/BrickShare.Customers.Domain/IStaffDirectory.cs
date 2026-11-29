using System.Threading;
using System.Threading.Tasks;

namespace BrickShare.Customers.Domain;

public interface IStaffDirectory
{
    Task<DirectoryUser?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    Task AssignRoleAsync(string userId, StaffRole role, CancellationToken cancellationToken);
}