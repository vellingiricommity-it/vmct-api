using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace VMCT.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var applicationAssembly = Assembly.GetExecutingAssembly();
        services.AddValidatorsFromAssembly(applicationAssembly);
        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(applicationAssembly));

        return services;
    }
}
