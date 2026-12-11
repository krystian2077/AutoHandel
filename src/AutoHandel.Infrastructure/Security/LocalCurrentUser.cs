using AutoHandel.Application.Abstractions;

namespace AutoHandel.Infrastructure.Security;

/// <summary>
/// Stand-in until user accounts exist (phase F8): nobody is logged in, everything is allowed,
/// and AuditLog.AppUserId stays empty.
/// </summary>
public sealed class LocalCurrentUser : ICurrentUser
{
    public int? UserId => null;

    public bool IsAuthenticated => false;

    // TODO(krystian): F8 – real permissions from AppUser and roles.
    public bool HasPermission(string permission) => true;
}
