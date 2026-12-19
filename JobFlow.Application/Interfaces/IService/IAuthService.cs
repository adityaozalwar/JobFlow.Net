using JobFlow.Application.DTOs;

namespace JobFlow.Application.Interfaces.IService;

public interface IAuthService
{
    Task<ApiResponse> RegisterAsync(RegisterRequest request);
    Task<ApiResponse> LoginAsync(LoginRequest request);
    Task<ApiResponse> GetProfileAsync(string userId);
}