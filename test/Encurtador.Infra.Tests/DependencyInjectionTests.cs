namespace Encurtador.Infra.Tests;

public class DependencyInjectionTests
{
    private static readonly Dictionary<string, string?> ValidSettings = new()
    {
        ["Hashids:Secret"] = "test-secret",
        ["Cassandra:ContactPoint"] = "localhost",
        ["Cassandra:Port"] = "9999",
        ["Cassandra:Keyspace"] = "test"
    };

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddInfra_WithoutHashidsSecret_Throws(string? secret)
    {
        var settings = new Dictionary<string, string?>(ValidSettings) { ["Hashids:Secret"] = secret };

        var exception = Assert.Throws<InvalidOperationException>(
            () => new ServiceCollection().AddInfra(Configuration(settings)));

        Assert.Contains("Hashids:Secret", exception.Message);
    }

    [Fact]
    public void AddInfra_WithoutCassandraSection_Throws()
    {
        var settings = new Dictionary<string, string?> { ["Hashids:Secret"] = "test-secret" };

        var exception = Assert.Throws<InvalidOperationException>(
            () => new ServiceCollection().AddInfra(Configuration(settings)));

        Assert.Contains("Cassandra", exception.Message);
    }

    [Theory]
    [InlineData(typeof(IShortUrl))]
    [InlineData(typeof(IShortCodeGenerator))]
    [InlineData(typeof(IIdBlockRepository))]
    [InlineData(typeof(IdGenerator))]
    [InlineData(typeof(ISession))]
    public void AddInfra_RegistersServiceAsSingleton(Type serviceType)
    {
        var services = new ServiceCollection().AddInfra(Configuration(ValidSettings));

        var descriptor = Assert.Single(services, d => d.ServiceType == serviceType);
        Assert.Equal(ServiceLifetime.Singleton, descriptor.Lifetime);
    }

    [Fact]
    public void AddInfra_BindsCassandraSettings()
    {
        using var provider = new ServiceCollection()
            .AddInfra(Configuration(ValidSettings))
            .BuildServiceProvider();

        var settings = provider.GetRequiredService<DbSettings>();

        Assert.Equal("localhost", settings.ContactPoint);
        Assert.Equal(9999, settings.Port);
        Assert.Equal("test", settings.Keyspace);
    }

    private static IConfiguration Configuration(Dictionary<string, string?> settings) =>
        new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
}
