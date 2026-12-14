using Backend.Application.Common;
using Backend.Application.Common.Helpers;
using Backend.Application.DTOs;
using Backend.Application.DTOs.Requests;
using Backend.Application.DTOs.Responses;
using Backend.Application.Interfaces.Repositories;
using Backend.Application.Interfaces.Services;
using Backend.Application.Mappings;
using Backend.Domain.Entities;
using Backend.Domain.Result;
using Backend.Domain.Result.Errors;

namespace Backend.Application.Services;

public class UserService(
    IUserRepository userRepository, 
    IUserLookup userLookup,
    TimeProvider clock) : IUserService
{
    private readonly IUserRepository _repo = userRepository;
    private readonly IUserLookup _lookup = userLookup;

    public async Task<Result<UserDTO>> CreateUserAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        if(await _lookup.NameExistsAsync(request.Username))
            return UserErrors.UsernameAlreadyExists;
            
        var now = TimeHelper.Now(clock);
        var user = new User
        {
            UserId = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = null,
            CreatedAt = now,
            EditedAt = now
        };
        var saved = await _repo.CreateUser(user, ct);
        if(saved is null)
            return UserErrors.NotFound;
        
        return saved.ToDto();
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        if(!await _repo.DeleteAsync(id, ct))
            return MatchErrors.NotFound;
        return Result.Success();
    }

    public async Task<Result<PagedResult<UserDTO>>> GetAllAsync(PageRequest request, CancellationToken ct = default) => 
        (await _repo.GetAllAsync(request, ct)).Map(u => u.ToDto());

    public async Task<Result<UserDTO>> GetByUsenameAsync(string username, CancellationToken ct = default)
    {
        var user = await _repo.GetByUsernameAsync(username, ct);
        if(user is null)
            return UserErrors.NotFound;
        
        return user.ToDto();
    }

    public async Task<Result<UserDTO>> GetByUserIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _repo.GetByUserIdAsync(id, ct);
        if(user is null)
            return UserErrors.NotFound;
        
        return user.ToDto();
    }

    public async Task<Result<IReadOnlyCollection<UsernameToIdResponse>>> GetIdsFromUsernamesAsync(IReadOnlyCollection<string> names, CancellationToken ct = default)
    {
        var ids = await _repo.GetIdsFromNamesAsync(names, ct);    
        if(ids is null)
        {
            return UserErrors.NotFound;
        }
        return Result<IReadOnlyCollection<UsernameToIdResponse>>.Success(ids);
    }
}
