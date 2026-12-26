using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VMCT.Application.Common.Persistence;
using VMCT.Application.Identity;
using VMCT.Infrastructure.DbContext;
using VMCT.Infrastructure.Identity;
using VMCT.Infrastructure.Repository;

namespace VMCT.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration["VMCT_DB_CONNECTION"]
            ?? configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set the VMCT_DB_CONNECTION environment variable or ConnectionStrings:Default configuration value.");
        }

        services.AddDbContext<VmctDbContext>(options =>
            options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddSingleton<IPasswordHashService, Pbkdf2PasswordHashService>();

        return services;
    }
}
