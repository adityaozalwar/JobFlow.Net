using JobFlow.Application.DTOs;
using JobFlow.Application.Models;

namespace JobFlow.Application.Interfaces.IRepository;

public interface IAuthRepository
{
    Task<CreateUserResult> CreateUserAsync(string email, string password, string role);

    /// <summary>Returns null for unknown user, wrong password or locked-out account.</summary>
    Task<AuthUser?> ValidateCredentialsAsync(string email, string password);

    Task<AuthUser?> GetByIdAsync(string userId);
}