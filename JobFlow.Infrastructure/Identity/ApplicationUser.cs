using JobFlow.Core.Models;
using Microsoft.AspNetCore.Identity;

namespace JobFlow.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
