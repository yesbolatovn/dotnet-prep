using System.Reflection;
using ApiPractice.Shared;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace ApiPractice;

// Wires up either your controllers or the reference ones. You do not have to edit this.
public static class AppFactory
{
    public static WebApplication Create(bool useSolution, bool quiet = false)
    {
        var builder = WebApplication.CreateBuilder();
        if (quiet) builder.Logging.ClearProviders();

        var ns = useSolution ? "ApiPractice.Solutions" : "ApiPractice.Exercises";
        builder.Services.AddControllers().ConfigureApplicationPartManager(manager =>
        {
            manager.FeatureProviders.Remove(manager.FeatureProviders.OfType<ControllerFeatureProvider>().First());
            manager.FeatureProviders.Add(new NamespaceControllers(ns));
        });

        builder.Services.AddSingleton<IStoreRepository, InMemoryStoreRepository>();
        builder.Services.AddSingleton<IValueRepository, InMemoryValueRepository>();

        IOrdersSetup orders = useSolution ? new Solutions.OrdersSetup() : new Exercises.OrdersSetup();
        orders.AddServices(builder.Services);

        var app = builder.Build();
        orders.UseMiddleware(app);
        app.MapControllers();
        return app;
    }

    private class NamespaceControllers(string ns) : ControllerFeatureProvider
    {
        protected override bool IsController(TypeInfo type) => type.Namespace == ns && base.IsController(type);
    }
}
