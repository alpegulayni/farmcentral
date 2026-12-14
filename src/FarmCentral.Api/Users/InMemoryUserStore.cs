using System.Collections.Concurrent;
using Microsoft.AspNetCore.Identity;

namespace FarmCentral.Api.Users;

public sealed class InMemoryUserStore
{
    private readonly ConcurrentDictionary<Guid, UserRecord> _users = new();
    private readonly PasswordHasher<UserRecord> _hasher = new();

    public InMemoryUserStore()
    {
        AddSeed("11111111-1111-1111-1111-111111111111", "Admin", "User", "admin@farmcentral.com", "Admin123!", UserRole.Admin);
        AddSeed("22222222-2222-2222-2222-222222222222", "Farm", "Manager", "manager@farmcentral.com", "Manager123!", UserRole.Manager);
        AddSeed("33333333-3333-3333-3333-333333333333", "Farm", "Staff", "staff@farmcentral.com", "Staff123!", UserRole.Staff);
    }

    public IReadOnlyList<UserDto> GetAll() => _users.Values.OrderBy(x => x.LastName).ThenBy(x => x.FirstName).Select(ToDto).ToArray();
    public UserDto? GetById(Guid id) => _users.TryGetValue(id, out var user) ? ToDto(user) : null;
    public UserRecord? FindByEmail(string email) => _users.Values.FirstOrDefault(x => string.Equals(x.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));
    public UserRecord? FindById(Guid id) => _users.TryGetValue(id, out var user) ? user : null;

    public UserDto? Create(CreateUserRequest request)
    {
        if (FindByEmail(request.Email) is not null) return null;
        var user = new UserRecord(Guid.NewGuid(), request.FirstName.Trim(), request.LastName.Trim(), request.Email.Trim(), request.Role);
        user.PasswordHash = _hasher.HashPassword(user, request.Password);
        _users[user.Id] = user;
        return ToDto(user);
    }

    public bool VerifyPassword(UserRecord user, string password) =>
        _hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;

    public UserDto? Update(Guid id, string firstName, string lastName, string email)
    {
        if (!_users.TryGetValue(id, out var user)) return null;
        var duplicate = FindByEmail(email);
        if (duplicate is not null && duplicate.Id != id) throw new InvalidOperationException("Email is already in use.");
        user.FirstName = firstName.Trim(); user.LastName = lastName.Trim(); user.Email = email.Trim();
        user.UpdatedAt = DateTimeOffset.UtcNow;
        return ToDto(user);
    }

    public bool SetActive(Guid id, bool isActive)
    {
        if (!_users.TryGetValue(id, out var user)) return false;
        user.IsActive = isActive; user.UpdatedAt = DateTimeOffset.UtcNow;
        return true;
    }

    public bool Delete(Guid id) => _users.TryRemove(id, out _);

    private void AddSeed(string id, string firstName, string lastName, string email, string password, UserRole role)
    {
        var user = new UserRecord(Guid.Parse(id), firstName, lastName, email, role);
        user.PasswordHash = _hasher.HashPassword(user, password);
        _users[user.Id] = user;
    }

    private static UserDto ToDto(UserRecord user) =>
        new(user.Id, user.FirstName, user.LastName, user.Email, user.Role.ToString(), user.IsActive, user.CreatedAt, user.UpdatedAt);
}

public sealed class UserRecord(Guid id, string firstName, string lastName, string email, UserRole role)
{
    public Guid Id { get; } = id;
    public string FirstName { get; set; } = firstName;
    public string LastName { get; set; } = lastName;
    public string Email { get; set; } = email;
    public UserRole Role { get; set; } = role;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
}
