namespace Encurtador.Infra.Context;

// Precisa ser singleton: o cluster e a sessão são reaproveitados por toda a API.
public sealed class AppDbContext : IDisposable
{
    private readonly Cluster _cluster;

    public AppDbContext(DbSettings settings)
    {
        _cluster = Cluster.Builder()
            .AddContactPoint(settings.ContactPoint)
            .WithPort(settings.Port)
            .WithCredentials(settings.Username, settings.Password)
            .Build();

        Session = _cluster.Connect(settings.Keyspace);
    }

    public ISession Session { get; }

    public void Dispose() => _cluster.Dispose();
}
