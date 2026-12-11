using System.Diagnostics.CodeAnalysis;

namespace AutoHandel.Domain.Common;

/// <summary>
/// A business error: an expected outcome, not a crash (ADR-006).
/// Code is stable and is the key for the Polish message in the UI resources; Message is a fallback for logs.
/// PropertyName is set for validation errors, so a form can show the message next to the right field.
/// </summary>
[SuppressMessage("Naming", "CA1716:Identifiers should not match keywords",
    Justification = "C#-only project; Error is the agreed name (docs/NAMING.md).")]
public sealed record Error(string Code, string Message, string? PropertyName = null);
