namespace Encurtador.Infra.Repositories;

public class ShortUrlRepository : IShortUrl
{
    private const string InsertCql =
        "INSERT INTO short_urls (short_code, long_url, created_at) VALUES (?, ?, ?) IF NOT EXISTS";

    private const string SelectByShortCodeCql =
        "SELECT short_code, long_url, created_at FROM short_urls WHERE short_code = ?";

    private readonly ISession _session;
    private PreparedStatement? _insert;
    private PreparedStatement? _selectByShortCode;

    public ShortUrlRepository(ISession session)
    {
        _session = session;
    }

    public async Task<bool> AddAsync(ShortUrl shortUrl)
    {
        _insert ??= await _session.PrepareAsync(InsertCql);

        var statement = _insert.Bind(
            shortUrl.ShortCode,
            shortUrl.LongUrl,
            new DateTimeOffset(shortUrl.CreatedAt));

        var rows = await _session.ExecuteAsync(statement);

        // Com IF NOT EXISTS, [applied] é false quando o código já existe.
        return rows.First().GetValue<bool>("[applied]");
    }

    public async Task<ShortUrl?> GetByShortCodeAsync(string shortCode)
    {
        _selectByShortCode ??= await _session.PrepareAsync(SelectByShortCodeCql);

        var rows = await _session.ExecuteAsync(_selectByShortCode.Bind(shortCode));
        var row = rows.FirstOrDefault();

        if (row is null)
            return null;

        return new ShortUrl(
            row.GetValue<string>("short_code"),
            row.GetValue<string>("long_url"),
            row.GetValue<DateTimeOffset>("created_at").UtcDateTime);
    }
}
