using JobFlow.Application.DTOs;
using JobFlow.Application.Interfaces.IRepository;
using JobFlow.Application.Models;
using JobFlow.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace JobFlow.Infrastructure.Repository;

public class AuthRepository( UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager) : IAuthRepository
{
    public async Task<CreateUserResult> CreateUserAsync(string email, string password, string role)
    {
        if (!await roleManager.RoleExistsAsync(role))
            return new CreateUserResult { Errors = ["Role is not configured"] };

        var user = new ApplicationUser { UserName = email, Email = email };

        var create = await userManager.CreateAsync(user, password);
        if (!create.Succeeded)
        {
            var duplicate = create.Errors.Any(e =>
                e.Code is "DuplicateUserName" or "DuplicateEmail");

            return new CreateUserResult
            {
                IsDuplicate = duplicate,
                Errors = create.Errors.Select(e => e.Description).ToList()
            };
        }

        var addRole = await userManager.AddToRoleAsync(user, role);
        if (!addRole.Succeeded)
        {
            await userManager.DeleteAsync(user); // compensate so we don't leave a role-less user
            return new CreateUserResult
            {
                Errors = addRole.Errors.Select(e => e.Description).ToList()
            };
        }

        return new CreateUserResult { Succeeded = true, User = await MapAsync(user) };
    }

    public async Task<AuthUser?> ValidateCredentialsAsync(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null) return null;

        if (await userManager.IsLockedOutAsync(user)) return null;

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            await userManager.AccessFailedAsync(user);
            return null;
        }

        await userManager.ResetAccessFailedCountAsync(user);
        return await MapAsync(user);
    }

    public async Task<AuthUser?> GetByIdAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user is null ? null : await MapAsync(user);
    }

    private async Task<AuthUser> MapAsync(ApplicationUser user) => new()
    {
        Id = user.Id,
        Email = user.Email ?? string.Empty,
        Roles = (await userManager.GetRolesAsync(user)).ToList()
    };
}