namespace Encurtador.Application.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddApplication_RegistersUrlShortServiceAsScoped()
    {
        var services = new ServiceCollection().AddApplication();

        var descriptor = Assert.Single(services, d => d.ServiceType == typeof(IUrlShortService));
        Assert.Equal(typeof(UrlShortService), descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
    }
}
