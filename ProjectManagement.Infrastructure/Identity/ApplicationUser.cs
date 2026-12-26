using Microsoft.AspNetCore.Identity;

namespace ProjectManagement.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    // Personal information
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; }
    public string? Bio { get; set; }

    // Account information
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? DeletedAt { get; set; }

    // Automatic lockout
    public int FailedLoginAttempts { get; set; }
    public DateTime? LockedUntil { get; set; }
    public string? LockoutReason { get; set; }

    // Administrative lockout
    public bool IsAdminLocked { get; set; }
    public DateTime? AdminLockedUntil { get; set; }
    public AdminLockCategory? AdminLockCategory { get; set; }
    public string? AdminLockDescription { get; set; }
    public string? AdminLockedById { get; set; }
}