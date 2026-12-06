using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VMCT.Infrastructure.Interfaces.Base;
using VMCT.Infrastructure.Interfaces.UnitOfWork;
using VMCT.Infrastructure.Interfaces.User;
using VMCT.Infrastructure.DbContext;
using VMCT.Infrastructure.Repository.Base;
using VMCT.Infrastructure.Repository.UnitOfWork;
using VMCT.Infrastructure.Repository.User;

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
        services.AddScoped(typeof(IBaseRepository<,>), typeof(BaseRepository<,>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
