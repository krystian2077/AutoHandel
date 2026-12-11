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

        // Handlers (scoped) and validators are registered here as the features arrive, for example:
        // services.AddScoped<ICommandHandler<PurchaseVehicleCommand, Result<int>>, PurchaseVehicleHandler>();
        // services.AddScoped<IValidator<PurchaseVehicleCommand>, PurchaseVehicleValidator>();
        return services;
    }
}
