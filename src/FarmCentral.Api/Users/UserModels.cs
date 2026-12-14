namespace FarmCentral.Api.Users;

public enum UserRole
{
    Admin = 1,
    Manager = 2,
    Staff = 3
}

public sealed record UserDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record CreateUserRequest(string FirstName, string LastName, string Email, string Password, UserRole Role);
public sealed record UpdateUserRequest(string FirstName, string LastName, string Email);
public sealed record UpdateUserStatusRequest(bool IsActive);
public sealed record LoginRequest(string Email, string Password);
public sealed record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt, UserDto User);
public sealed record UpdateOwnProfileRequest(string FirstName, string LastName);
