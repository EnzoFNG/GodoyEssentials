using GodoyEssentials.Handlers;
using GodoyEssentials.Mediator;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace GodoyEssentials.IoC;

public static class NativeInjector
{
    public static IServiceCollection RegisterInternalServices(
        this IServiceCollection services,
        params Assembly[] additionalAssemblies)
    {
        services.AddMediatorConfiguration();
        services.AddScoped<IMediatorHandler, MediatorHandler>();

        var loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies().ToList();

        if (additionalAssemblies is { Length: > 0 })
        {
            foreach (var assembly in additionalAssemblies)
            {
                if (!loadedAssemblies.Contains(assembly))
                    loadedAssemblies.Add(assembly);
            }
        }

        services.Scan(scan => scan
            .FromAssemblies(loadedAssemblies)
            .AddClasses(classes => classes.AssignableTo<ITransientService>())
                .AsImplementedInterfaces()
                .WithTransientLifetime()
            .AddClasses(classes => classes.AssignableTo<IScopedService>())
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo<ISingletonService>())
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(IRequestHandler<,>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<,>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(IQueryHandler<>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(IQueryHandler<,>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(IEventHandler<>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime());

        return services;
    }
}