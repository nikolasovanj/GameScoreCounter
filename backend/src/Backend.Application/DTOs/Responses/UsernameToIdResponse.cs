namespace Backend.Application.DTOs.Responses;

public record UsernameToIdResponse(
    Guid Id,
    string Username
);
