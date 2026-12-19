namespace JobFlow.Application.Models;

public record JwtTokenResult(string Token, DateTime ExpiresAtUtc);