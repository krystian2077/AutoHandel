namespace AutoHandel.Application.Abstractions;

/// <summary>
/// Who is using the application. Read by AuthorizationDecorator and by the audit log.
/// Implemented later with user accounts and roles (phase F8).
/// </summary>
public interface ICurrentUser
{
    int? UserId { get; }

    bool IsAuthenticated { get; }

    bool HasPermission(string permission);
}
