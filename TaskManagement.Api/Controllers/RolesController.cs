using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlowAPI.DTOs;
using TaskFlowAPI.Model;

namespace TaskFlowAPI.Controllers;

[Route("api/[controller]")]
[Authorize]
[ApiController]
public class RolesController : ControllerBase
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public RolesController(
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var roles = await _roleManager.Roles
            .OrderBy(role => role.Name)
            .Select(role => new RoleDto(
                role.Id,
                role.Name ?? string.Empty))
            .ToListAsync();

        return Ok(roles);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);

        if (role is null)
        {
            return NotFound();
        }

        return Ok(ToRoleDto(role));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateRoleDto dto)
    {
        var name = dto.Name.Trim();
        AddInvalidNameError(name);

        if (await _roleManager.RoleExistsAsync(name))
        {
            ModelState.AddModelError(nameof(dto.Name), "A role with this name already exists.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var role = new IdentityRole(name);
        var result = await _roleManager.CreateAsync(role);

        if (!result.Succeeded)
        {
            AddIdentityErrors(result);
            return ValidationProblem(ModelState);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = role.Id },
            ToRoleDto(role));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, UpdateRoleDto dto)
    {
        var role = await _roleManager.FindByIdAsync(id);

        if (role is null)
        {
            return NotFound();
        }

        var name = dto.Name.Trim();
        AddInvalidNameError(name);

        var nameAlreadyExists = await _roleManager.Roles
            .Where(existingRole => existingRole.Id != role.Id)
            .AnyAsync(existingRole => existingRole.Name != null && existingRole.Name.ToUpper() == name.ToUpper());

        if (nameAlreadyExists)
        {
            ModelState.AddModelError(nameof(dto.Name), "A role with this name already exists.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        role.Name = name;
        var result = await _roleManager.UpdateAsync(role);

        if (!result.Succeeded)
        {
            AddIdentityErrors(result);
            return ValidationProblem(ModelState);
        }

        return Ok(ToRoleDto(role));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);

        if (role is null)
        {
            return NotFound();
        }

        var users = await _userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);

        if (users.Count > 0)
        {
            ModelState.AddModelError(
                nameof(RoleDto.Name),
                "The role cannot be deleted because it is assigned to one or more users.");
            return ValidationProblem(ModelState);
        }

        var result = await _roleManager.DeleteAsync(role);

        if (!result.Succeeded)
        {
            AddIdentityErrors(result);
            return ValidationProblem(ModelState);
        }

        return NoContent();
    }

    private static RoleDto ToRoleDto(IdentityRole role)
    {
        return new RoleDto(
            role.Id,
            role.Name ?? string.Empty);
    }

    private void AddInvalidNameError(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError(nameof(CreateRoleDto.Name), "Role name is required.");
        }
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            var key = error.Code switch
            {
                "DuplicateRoleName" => nameof(CreateRoleDto.Name),
                _ => string.Empty
            };

            ModelState.AddModelError(key, error.Description);
        }
    }
}
