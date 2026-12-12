using AutoHandel.Domain.Common;

namespace AutoHandel.Application.TaxScenarios;

/// <summary>One row of the tax scenario list (Z1–Z9 purchase, S1–S5 sale) with the taxes each one triggers.</summary>
public sealed record TaxScenarioListItem
{
    public required int TaxScenarioId { get; init; }

    public required string Code { get; init; }

    public required string Name { get; init; }

    public required TaxScenarioKind Kind { get; init; }

    public required bool HasCustomsDuty { get; init; }

    public required bool HasExcise { get; init; }

    public required bool HasPcc { get; init; }

    public required bool HasImportVat { get; init; }

    public decimal? VatRate { get; init; }

    public required bool IsMarginScheme { get; init; }
}
