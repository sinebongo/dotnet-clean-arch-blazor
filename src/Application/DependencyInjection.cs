using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArch.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            cfg.AddOpenBehavior(typeof(Common.Behaviours.UnhandledExceptionBehaviour<,>));
            cfg.AddOpenBehavior(typeof(Common.Behaviours.ValidationBehaviour<,>));
            cfg.AddOpenBehavior(typeof(Common.Behaviours.LoggingBehaviour<,>));
        });

        return services;
    }
}
