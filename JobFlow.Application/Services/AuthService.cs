using JobFlow.Application.Constansts;
using JobFlow.Application.DTOs;
using JobFlow.Application.Interfaces.IRepository;
using JobFlow.Application.Interfaces.IService;

namespace JobFlow.Application.Services;

public class AuthService(IAuthRepository repository, IJwtTokenGenerator tokenGenerator) : IAuthService
{
    public async Task<ApiResponse> RegisterAsync(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var result = await repository.CreateUserAsync(email, request.Password, AppRoles.User);

        if (result.IsDuplicate)
            return ApiResponse.Fail(409, "Email is already registered");

        if (!result.Succeeded)
            return ApiResponse.Fail(400, "Registration failed", result.Errors);

        return ApiResponse.Ok("Registration successful", result.User);
    }

    public async Task<ApiResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await repository.ValidateCredentialsAsync(email, request.Password);
        if (user is null)
            return ApiResponse.Fail(401, "Invalid email or password");

        var token = tokenGenerator.GenerateToken(user);

        return ApiResponse.Ok("Login successful", new AuthResponse
        {
            AccessToken = token.Token,
            ExpiresAtUtc = token.ExpiresAtUtc,
            User = user
        });
    }

    public async Task<ApiResponse> GetProfileAsync(string userId)
    {
        var user = await repository.GetByIdAsync(userId);
        return user is null
            ? ApiResponse.NotFound("User not found")
            : ApiResponse.Ok("Profile retrieved", user);
    }
}