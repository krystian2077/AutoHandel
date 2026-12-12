using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace AutoHandel.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Turns an entity entry into the text columns of AuditLog: the key and the values as JSON.
/// Insert: all new values. Update: only changed columns, before and after. Delete: the whole row before.
/// </summary>
internal static class AuditValues
{
    public static string PrimaryKey(EntityEntry entry)
    {
        var key = entry.Metadata.FindPrimaryKey()!;
        // Invariant culture: the key must read the same on every computer, whatever its regional settings.
        return string.Join(",", key.Properties.Select(
            p => Convert.ToString(entry.Property(p.Name).CurrentValue, CultureInfo.InvariantCulture)));
    }

    public static string OldValues(EntityEntry entry, string operation) =>
        ToJson(SelectProperties(entry, operation).ToDictionary(p => p.Metadata.Name, p => p.OriginalValue));

    public static string NewValues(EntityEntry entry, string operation) =>
        ToJson(SelectProperties(entry, operation).ToDictionary(p => p.Metadata.Name, p => p.CurrentValue));

    private static IEnumerable<PropertyEntry> SelectProperties(EntityEntry entry, string operation) =>
        operation == AuditOperation.Update ? entry.Properties.Where(p => p.IsModified) : entry.Properties;

    private static string ToJson(Dictionary<string, object?> values) => JsonSerializer.Serialize(values);
}
