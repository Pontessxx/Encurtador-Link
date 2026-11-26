namespace Encurtador.WebApi.Tests.Fixtures;

// Sobe a API em memória, trocando o que depende do Cassandra por substitutos.
public class ApiFactory : WebApplicationFactory<Program>
{
    public IShortUrl Repository { get; } = Substitute.For<IShortUrl>();
    public IShortCodeGenerator Generator { get; } = Substitute.For<IShortCodeGenerator>();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("Hashids:Secret", "test-secret");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IShortUrl>();
            services.RemoveAll<IShortCodeGenerator>();
            services.AddSingleton(Repository);
            services.AddSingleton(Generator);
        });
    }

    public HttpClient CreateApiClient() => CreateClient(new WebApplicationFactoryClientOptions
    {
        // O 302 precisa chegar ao teste, sem seguir para o destino.
        AllowAutoRedirect = false,
        BaseAddress = new Uri("https://localhost")
    });
}
