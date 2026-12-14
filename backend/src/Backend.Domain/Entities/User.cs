using System.Net.Mail;

namespace Backend.Domain.Entities;

public class User
{
    public Guid UserId { get; set;}
    public string Username { get; set;} = string.Empty;
    public string? PasswordHash { get; set;}
    public string? Email { get; set;}
    public DateTime EditedAt { get; set;}
    public DateTime CreatedAt { get; set;} = DateTime.UtcNow;
}
