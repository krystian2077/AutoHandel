namespace AutoHandel.Infrastructure.Persistence.Interceptors;

/// <summary>Values of AuditLog.Operation (CHECK constraint CK_AuditLog_Operation: I, U, D).</summary>
internal static class AuditOperation
{
    public const string Insert = "I";
    public const string Update = "U";
    public const string Delete = "D";
}
