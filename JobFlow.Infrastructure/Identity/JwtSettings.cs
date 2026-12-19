using System.ComponentModel.DataAnnotations;

namespace JobFlow.Infrastructure.Identity;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    [Required, MinLength(32)]
    public string SecretKey { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Range(1, 120)]
    public int AccessTokenMinutes { get; set; } = 15;
}