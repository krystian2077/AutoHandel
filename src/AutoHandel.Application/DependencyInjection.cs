using AutoHandel.Application.Branches;
using AutoHandel.Application.Brands;
using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.Common.Messaging;
using AutoHandel.Application.CompanySettings;
using AutoHandel.Application.CostCategories;
using AutoHandel.Application.Countries;
using AutoHandel.Application.Customers;
using AutoHandel.Application.PurchaseSources;
using AutoHandel.Application.ServiceProviders;
using AutoHandel.Application.TaxScenarios;
using Microsoft.Extensions.DependencyInjection;

namespace AutoHandel.Application;

/// <summary>Registers the Application layer. Called once from MauiProgram (the composition root).</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Singleton is safe: the dispatcher holds only the scope factory and creates a scope per call.
        services.AddSingleton<IDispatcher, Dispatcher>();

        // Lists: the generic handler for each list item type; Infrastructure registers the matching IListQuery.
        services.AddList<BrandListItem>();
        services.AddList<CountryListItem>();
        services.AddList<BranchListItem>();
        services.AddList<CustomerListItem>();
        services.AddList<PurchaseSourceListItem>();
        services.AddList<ServiceProviderListItem>();
        services.AddList<CostCategoryListItem>();
        services.AddList<TaxScenarioListItem>();
        services.AddList<CompanySettingListItem>();

        // Command handlers and validators are registered one by one as the features arrive, for example:
        // services.AddScoped<ICommandHandler<PurchaseVehicleCommand, Result<int>>, PurchaseVehicleHandler>();
        // services.AddScoped<IValidator<PurchaseVehicleCommand>, PurchaseVehicleValidator>();
        return services;
    }

    // The DI container cannot match IQueryHandler<GetListQuery<T>, PagedResult<T>> to GetListHandler<T>
    // on its own (the type arguments differ in shape), so every list is registered with this one line.
    private static void AddList<TItem>(this IServiceCollection services) =>
        services.AddScoped<IQueryHandler<GetListQuery<TItem>, PagedResult<TItem>>, GetListHandler<TItem>>();
}
