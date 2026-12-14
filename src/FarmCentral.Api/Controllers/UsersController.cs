using System.Security.Claims;
using FarmCentral.Api.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public sealed class UsersController(InMemoryUserStore users) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public ActionResult<IReadOnlyList<UserDto>> GetAll() => Ok(users.GetAll());

    [HttpGet("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public ActionResult<UserDto> GetById(Guid id) =>
        users.GetById(id) is { } user ? Ok(user) : NotFound();

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public ActionResult<UserDto> Create(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName) ||
            !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8 ||
            !Enum.IsDefined(request.Role))
            return BadRequest("Provide valid names, email, password (at least 8 characters), and role.");
        var created = users.Create(request);
        return created is null ? Conflict("Email is already registered.") : CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public ActionResult<UserDto> Update(Guid id, UpdateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName) ||
            !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(request.Email))
            return BadRequest("Valid first name, last name, and email are required.");
        try
        {
            var updated = users.Update(id, request.FirstName, request.LastName, request.Email);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public IActionResult SetStatus(Guid id, UpdateUserStatusRequest request)
    {
        if (CurrentUserId() == id && !request.IsActive) return BadRequest("You cannot deactivate your own account.");
        return users.SetActive(id, request.IsActive) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public IActionResult Delete(Guid id)
    {
        if (CurrentUserId() == id) return BadRequest("You cannot delete your own account.");
        return users.Delete(id) ? NoContent() : NotFound();
    }

    [HttpPut("me")]
    public ActionResult<UserDto> UpdateMyProfile(UpdateOwnProfileRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
            return BadRequest("First name and last name are required.");
        var id = CurrentUserId();
        var current = users.FindById(id);
        if (current is null) return NotFound();
        var updated = users.Update(id, request.FirstName, request.LastName, current.Email);
        return Ok(updated);
    }

    private Guid CurrentUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
