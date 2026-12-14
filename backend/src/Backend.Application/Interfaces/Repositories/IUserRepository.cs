using Backend.Application.Common;
using Backend.Application.DTOs.Requests;
using Backend.Application.DTOs.Responses;
using Backend.Domain.Entities;

namespace Backend.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUserIdAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyCollection<UsernameToIdResponse>> GetIdsFromNamesAsync(IReadOnlyCollection<string> names, CancellationToken ct = default);
    Task<PagedResult<User>> GetAllAsync(PageRequest page, CancellationToken ct = default);
    Task<User?> CreateUser(User user, CancellationToken ct = default);
}
