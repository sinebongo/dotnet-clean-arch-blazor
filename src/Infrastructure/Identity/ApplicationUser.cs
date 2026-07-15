using Microsoft.AspNetCore.Identity;

namespace CleanArch.Infrastructure.Identity;

// Extend this with whatever profile fields your app needs
// (DisplayName, AvatarUrl, TenantId for multi-tenant setups, etc).
public class ApplicationUser : IdentityUser<Guid>
{
    public string? DisplayName { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
