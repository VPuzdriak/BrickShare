using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using BrickShare.Customers.Domain;

namespace BrickShare.Customers.Api.Tests;

public sealed class FakeStaffDirectory : IStaffDirectory
{
    private readonly Dictionary<string, DirectoryUser> _users = [];
    private readonly Dictionary<string, StaffRole> _roles = [];

    public FakeStaffDirectory WithUser(string id, string email, string displayName)
    {
        _users[id] = new DirectoryUser(id, email, displayName);

        return this;
    }

    public FakeStaffDirectory WithRole(string id, StaffRole role)
    {
        _roles[id] = role;

        return this;
    }

    public Task<DirectoryUser?> FindByEmailAsync(string email, CancellationToken cancellationToken) =>
        Task.FromResult(_users.Values.FirstOrDefault(user =>
            string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)));

    public Task<IReadOnlyList<StaffMember>> ListStaffAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<StaffMember>>(
            _roles.Select(pair => new StaffMember(pair.Key, _users[pair.Key].DisplayName, pair.Value)).ToList());

    public Task<StaffRole?> FindRoleAsync(string userId, CancellationToken cancellationToken) =>
        Task.FromResult(_roles.TryGetValue(userId, out var role) ? role : (StaffRole?)null);

    public Task AssignRoleAsync(string userId, StaffRole role, CancellationToken cancellationToken)
    {
        _roles[userId] = role;

        return Task.CompletedTask;
    }

    public Task RemoveRoleAsync(string userId, StaffRole role, CancellationToken cancellationToken)
    {
        if (_roles.TryGetValue(userId, out var current) && current == role)
        {
            _roles.Remove(userId);
        }

        return Task.CompletedTask;
    }
}