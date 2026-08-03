using System.Reflection;
using FluentValidation;
using GiftList.Application.Common.Abstractions.Behaviors;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Common.Abstractions.Mediators.Implementation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GiftList.Application.DI;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        // services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuditBehavior<,>));  // defer

        services.AddValidatorsFromAssembly(assembly);
        RegisterHandlers(services, assembly);
        services.AddScoped<IMediator, Mediator>();
        // services.AddScoped<IAuditEventCollector, AuditEventCollector>();     // defer with AuditBehavior
        // services.AddScoped<IPermissionResolver, PermissionResolver>();       // when you copy permissions
        // services.AddScoped<IClientContactResolver, ClientContactResolver>(); // drop - PostyLand only

        return services;
    }

    private static void RegisterHandlers(IServiceCollection services, Assembly assembly)
    {
        var handlerType = typeof(IRequestHandler<,>);
        var handlers = assembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .Where(t => t.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerType));

        foreach (var handler in handlers)
        {
            var interfaces = handler.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerType);
            foreach (var interfaceType in interfaces)
                services.AddTransient(interfaceType, handler);
        }
    }
}