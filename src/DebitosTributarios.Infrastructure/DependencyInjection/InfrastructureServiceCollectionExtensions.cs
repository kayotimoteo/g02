using DebitosTributarios.Infrastructure.Contexts;
using DebitosTributarios.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DebitosTributarios.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddSqliteInfrastructure(
        this IServiceCollection services,
        string rawConnectionString,
        string contentRootPath)
    {
        var settings = SqliteDatabaseSettings.Create(rawConnectionString, contentRootPath);
        var directoryPath = Path.GetDirectoryName(settings.DatabasePath);

        if (!string.IsNullOrWhiteSpace(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        services.AddSingleton(settings);
        services.AddDbContext<DebitosTributariosDbContext>(options =>
            options.UseSqlite(settings.ConnectionString));

        return services;
    }

    public static async Task InicializarPersistenciaAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DebitosTributariosDbContext>();

        await dbContext.Database.EnsureCreatedAsync();
    }
}
