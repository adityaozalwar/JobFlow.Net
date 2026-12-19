using JobFlow.Application.DTOs;

namespace JobFlow.Application.Models;

public class CreateUserResult
{
    public bool Succeeded { get; init; }
    public bool IsDuplicate { get; init; }
    public AuthUser? User { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = [];
}