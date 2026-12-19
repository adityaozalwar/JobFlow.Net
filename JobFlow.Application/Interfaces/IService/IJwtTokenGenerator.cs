using JobFlow.Application.DTOs;
using JobFlow.Application.Models;

namespace JobFlow.Application.Interfaces.IService;

public interface IJwtTokenGenerator
{
    JwtTokenResult GenerateToken(AuthUser user);
}