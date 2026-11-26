namespace Encurtador.Infra.Settings;

public class DbSettings
{
    public string ContactPoint { get; set; } = string.Empty;
    public int Port { get; set; } = 9042;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Keyspace { get; set; } = string.Empty;
}