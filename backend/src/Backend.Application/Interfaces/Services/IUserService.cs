using Backend.Application.Common;
using Backend.Application.DTOs;
using Backend.Application.DTOs.Requests;
using Backend.Application.DTOs.Responses;
using Backend.Domain.Result;

namespace Backend.Application.Interfaces.Services;

public interface IUserService
{
    Task<Result<UserDTO>> GetByUserIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<UserDTO>> GetByUsenameAsync(string username, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedResult<UserDTO>>> GetAllAsync(PageRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyCollection<UsernameToIdResponse>>> GetIdsFromUsernamesAsync(IReadOnlyCollection<string> names, CancellationToken ct = default);
    Task<Result<UserDTO>> CreateUserAsync(CreateUserRequest request, CancellationToken ct = default);
}
