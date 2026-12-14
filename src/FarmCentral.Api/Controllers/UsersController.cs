using FarmCentral.Api.Users;
using Microsoft.AspNetCore.Mvc;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
public sealed class UsersController(InMemoryUserStore users) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserDto>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<UserDto>> GetAll() => Ok(users.GetAll());

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<UserDto> GetById(Guid id) =>
        users.GetById(id) is { } user ? Ok(user) : NotFound();

    [HttpPost]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    public ActionResult<UserDto> Create(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName) ||
            !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8 ||
            !Enum.IsDefined(request.Role))
            return BadRequest("Provide valid names, email, password (at least 8 characters), and role.");

        var created = users.Create(request);
        return created is null
            ? Conflict("Email is already registered.")
            : CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPatch("{id:guid}/status")]
    public IActionResult SetStatus(Guid id, UpdateUserStatusRequest request) =>
        users.SetActive(id, request.IsActive) ? NoContent() : NotFound();

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id) =>
        users.Delete(id) ? NoContent() : NotFound();
}
