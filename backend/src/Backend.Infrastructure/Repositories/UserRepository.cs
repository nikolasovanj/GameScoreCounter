using Backend.Application.Common;
using Backend.Application.DTOs.Requests;
using Backend.Application.DTOs.Responses;
using Backend.Application.Interfaces.Repositories;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public async Task<User?> CreateUser(User user, CancellationToken ct = default)
    {
        var saved = await db.Users.AddAsync(user, ct);
        await db.SaveChangesAsync(ct);
        return saved.Entity;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var rows = await db.Users.Where(m => m.UserId.Equals(id)).ExecuteDeleteAsync(ct);
        return rows > 0;
    }

    public Task<PagedResult<User>> GetAllAsync(PageRequest page, CancellationToken ct = default) =>
        db.Users.AsNoTracking().OrderByDescending(u => u.Username).ToPagedResultAsync(page, ct);

    public Task<User?> GetByUserIdAsync(Guid id, CancellationToken ct) => 
        db.Users.Where(u => u.UserId.Equals(id)).FirstOrDefaultAsync(ct);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct) => 
        db.Users.Where(u => u.Username.Equals(username)).FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyCollection<UsernameToIdResponse>> GetIdsFromNamesAsync(IReadOnlyCollection<string> names, CancellationToken ct = default) => 
        [.. await db.Users.Where(u => names.Contains(u.Username)).Select(u => new UsernameToIdResponse(u.UserId, u.Username) ).ToListAsync(ct)];
}
