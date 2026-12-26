namespace ProjectManagement.Infrastructure.Identity;

public enum AdminLockCategory
{
    SuspiciousActivity,
    TermsViolation,
    Spam,
    Abuse,
    SecurityRisk,
    Other
}