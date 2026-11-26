namespace Encurtador.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddInfra(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var secret = configuration["Hashids:Secret"];
        if (string.IsNullOrWhiteSpace(secret))
            throw new InvalidOperationException("Configuration 'Hashids:Secret' is required.");

        services.AddSingleton<IHashids>(new Hashids(secret));
        services.AddSingleton<IIdBlockRepository, IdBlockRepository>();
        services.AddSingleton<IdGenerator>();
        services.AddSingleton<IShortCodeGenerator, ShortCodeGenerator>();

        var dbSettings = configuration.GetSection("Cassandra").Get<DbSettings>()
            ?? throw new InvalidOperationException("Configuration 'Cassandra' is required.");

        // A conexão só é aberta quando a sessão é usada pela primeira vez.
        services.AddSingleton(dbSettings);
        services.AddSingleton<AppDbContext>();
        services.AddSingleton<ISession>(provider => provider.GetRequiredService<AppDbContext>().Session);

        // Singleton para reaproveitar os comandos preparados.
        services.AddSingleton<IShortUrl, ShortUrlRepository>();

        return services;
    }
}
