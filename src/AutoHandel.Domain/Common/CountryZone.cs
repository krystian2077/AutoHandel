namespace AutoHandel.Domain.Common;

/// <summary>Customs zone of a country (Country.Zone, CK_Country_Zone). Decides duty and VAT on import.</summary>
public enum CountryZone : byte
{
    EuropeanUnion = 1,
    EftaEea = 2,
    OutsideEu = 3,
}
