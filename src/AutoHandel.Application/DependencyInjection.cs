using AutoHandel.Application.Brands;
using AutoHandel.Application.Common.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace AutoHandel.Application;

/// <summary>Registers the Application layer. Called once from MauiProgram (the composition root).</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Singleton is safe: the dispatcher holds only the scope factory and creates a scope per call.
        services.AddSingleton<IDispatcher, Dispatcher>();

        // Handlers are scoped: one instance per dispatcher call, together with the DbContext they use.
        services.AddScoped<IQueryHandler<GetBrandListQuery, IReadOnlyList<BrandListItem>>, GetBrandListHandler>();

        // Further handlers and validators follow the same pattern, for example:
        // services.AddScoped<ICommandHandler<PurchaseVehicleCommand, Result<int>>, PurchaseVehicleHandler>();
        // services.AddScoped<IValidator<PurchaseVehicleCommand>, PurchaseVehicleValidator>();
        return services;
    }
}
