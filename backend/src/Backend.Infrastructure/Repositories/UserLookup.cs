using Backend.Application.Interfaces.Repositories;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class UserLookup(AppDbContext db) : IUserLookup
{
    public async Task<bool> AllExistAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct = default) => 
        await db.Users.CountAsync(u => ids.Contains(u.UserId), ct) == ids.Count;

    public async Task<bool> AllNamesExistAsync(IReadOnlyCollection<string> names, CancellationToken ct = default) => 
        await db.Users.CountAsync(u => names.Contains(u.Username), ct) == names.Count;

    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) => 
        await db.Users.AnyAsync(u => u.UserId.Equals(id), ct);

    public async Task<bool> NameExistsAsync(string name, CancellationToken ct = default) => 
        await db.Users.AnyAsync(u => u.Username.Equals(name), ct);
}