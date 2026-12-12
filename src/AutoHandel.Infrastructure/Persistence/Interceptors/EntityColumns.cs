namespace AutoHandel.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Column names shared by every table (convention from db/001_schema.sql). Interceptors find them through
/// EF metadata, so the scaffolded entities need no extra interface.
/// </summary>
internal static class EntityColumns
{
    public const string IsActive = "IsActive";
    public const string CreatedAt = "CreatedAt";
    public const string UpdatedAt = "UpdatedAt";
}
