namespace AutoHandel.Domain.Common;

/// <summary>What a service provider does (ServiceProvider.Specialization, CK_ServiceProvider_Specialization).</summary>
public enum ServiceProviderSpecialization : byte
{
    Mechanic = 1,
    BodyShop = 2,
    Detailing = 3,
    Transport = 4,
    CustomsAgency = 5,
    Translator = 6,
    Other = 7,
}
