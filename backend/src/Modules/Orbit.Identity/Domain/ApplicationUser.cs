using Orbit.Identity.PublicApi;
using Orbit.SharedKernel;

namespace Orbit.Identity.Domain;

internal sealed class ApplicationUser : Entity
{
    private ApplicationUser() { }

    public string Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public string FullName { get; private set; } = default!;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public static ApplicationUser Create(string email, string passwordHash, string fullName, UserRole role)
    {
        var now = DateTime.UtcNow;
        return new ApplicationUser
        {
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            FullName = fullName,
            Role = role,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    public void Deactivate() { IsActive = false; UpdatedAt = DateTime.UtcNow; }
    public void Reactivate() { IsActive = true; UpdatedAt = DateTime.UtcNow; }
    public void SetPasswordHash(string hash) { PasswordHash = hash; UpdatedAt = DateTime.UtcNow; }
}