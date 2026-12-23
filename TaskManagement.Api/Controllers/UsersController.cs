using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskFlowAPI.DTOs;
using TaskFlowAPI.Model;

namespace TaskFlowAPI.Controllers;

[Route("api/[controller]")]
[Authorize]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userManager.Users.ToListAsync();
        var response = new List<UserDto>(users.Count);

        foreach (var user in users)
        {
            response.Add(await ToUserDtoAsync(user));
        }

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user is null)
        {
            return NotFound();
        }

        return Ok(await ToUserDtoAsync(user));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto dto)
    {
        var email = dto.Email.Trim();
        var roles = NormalizeRoles(dto.Roles);

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            ModelState.AddModelError(nameof(dto.Email), "A user with this email already exists.");
        }

        await AddMissingRolesToModelStateAsync(roles);

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var user = new ApplicationUser
        {
            UserName = email,
            FullName = dto.FullName,
            Email = email
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            AddIdentityErrors(result);
            return ValidationProblem(ModelState);
        }

        if (roles.Count > 0)
        {
            result = await _userManager.AddToRolesAsync(user, roles);

            if (!result.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                AddIdentityErrors(result, nameof(dto.Roles));
                return ValidationProblem(ModelState);
            }
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            await ToUserDtoAsync(user));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, UpdateUserDto dto)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user is null)
        {
            return NotFound();
        }

        var email = dto.Email.Trim();
        var roles = NormalizeRoles(dto.Roles);
        var existingEmailUser = await _userManager.FindByEmailAsync(email);

        if (existingEmailUser is not null && existingEmailUser.Id != user.Id)
        {
            ModelState.AddModelError(nameof(dto.Email), "A user with this email already exists.");
        }

        await AddMissingRolesToModelStateAsync(roles);

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        user.FullName = dto.FullName;
        user.Email = email;
        user.UserName = email;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            AddIdentityErrors(result);
            return ValidationProblem(ModelState);
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        var rolesToRemove = currentRoles
            .Except(roles, StringComparer.OrdinalIgnoreCase)
            .ToList();
        var rolesToAdd = roles
            .Except(currentRoles, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (rolesToRemove.Count > 0)
        {
            result = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);

            if (!result.Succeeded)
            {
                AddIdentityErrors(result, nameof(dto.Roles));
                return ValidationProblem(ModelState);
            }
        }

        if (rolesToAdd.Count > 0)
        {
            result = await _userManager.AddToRolesAsync(user, rolesToAdd);

            if (!result.Succeeded)
            {
                AddIdentityErrors(result, nameof(dto.Roles));
                return ValidationProblem(ModelState);
            }
        }

        return Ok(await ToUserDtoAsync(user));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user is null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (string.Equals(currentUserId, user.Id, StringComparison.Ordinal))
        {
            return Forbid();
        }

        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            AddIdentityErrors(result);
            return ValidationProblem(ModelState);
        }

        return NoContent();
    }

    private async Task<UserDto> ToUserDtoAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        return new UserDto(
            user.Id,
            user.FullName,
            user.Email ?? string.Empty,
            user.UserName ?? string.Empty,
            roles.ToList());
    }

    private async Task AddMissingRolesToModelStateAsync(IReadOnlyList<string> roles)
    {
        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                ModelState.AddModelError(nameof(CreateUserDto.Roles), $"The role '{role}' does not exist.");
            }
        }
    }

    private static List<string> NormalizeRoles(IReadOnlyList<string>? roles)
    {
        return roles?
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Select(role => role.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList() ?? [];
    }

    private void AddIdentityErrors(IdentityResult result, string key = "")
    {
        foreach (var error in result.Errors)
        {
            var modelStateKey = key;

            if (string.IsNullOrEmpty(key))
            {
                modelStateKey = error.Code switch
                {
                    "DuplicateEmail" => nameof(CreateUserDto.Email),
                    "DuplicateUserName" => nameof(CreateUserDto.Email),
                    "PasswordTooShort" or "PasswordRequires" => nameof(CreateUserDto.Password),
                    _ => string.Empty
                };
            }

            ModelState.AddModelError(modelStateKey, error.Description);
        }
    }
}
