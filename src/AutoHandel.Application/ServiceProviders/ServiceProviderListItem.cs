using AutoHandel.Domain.Common;

namespace AutoHandel.Application.ServiceProviders;

/// <summary>One row of the service provider list (workshops, transport, customs agencies).</summary>
public sealed record ServiceProviderListItem
{
    public required int ServiceProviderId { get; init; }

    public required string Name { get; init; }

    public required ServiceProviderSpecialization Specialization { get; init; }

    public string? Nip { get; init; }

    public string? City { get; init; }

    public string? Phone { get; init; }

    public byte? Rating { get; init; }
}
