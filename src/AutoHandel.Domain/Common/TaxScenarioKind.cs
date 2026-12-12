namespace AutoHandel.Domain.Common;

/// <summary>Whether a tax scenario applies to buying (Z1–Z9) or selling (S1–S5) a car (TaxScenario.Kind).</summary>
public enum TaxScenarioKind : byte
{
    Purchase = 1,
    Sale = 2,
}
