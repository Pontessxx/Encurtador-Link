namespace Encurtador.Infra.Tests.Repositories;

public class ShortUrlRepositoryTests
{
    private readonly ISession _session = Substitute.For<ISession>();
    private readonly PreparedStatement _statement = Substitute.For<PreparedStatement>();
    private readonly ShortUrlRepository _repository;

    public ShortUrlRepositoryTests()
    {
        _statement.Bind(Arg.Any<object[]>()).Returns(new BoundStatement());
        _session.PrepareAsync(Arg.Any<string>()).Returns(_statement);
        _repository = new ShortUrlRepository(_session);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AddAsync_ReturnsAppliedFlag(bool applied)
    {
        _session.ExecuteAsync(Arg.Any<IStatement>()).Returns(FakeRowSet.Applied(applied));
        var shortUrl = new ShortUrl("abc123", "https://example.com", DateTime.UtcNow);

        Assert.Equal(applied, await _repository.AddAsync(shortUrl));
    }

    [Fact]
    public async Task AddAsync_BindsValuesInColumnOrderAndExecutesStatement()
    {
        var bound = new BoundStatement();
        _statement.Bind(Arg.Any<object[]>()).Returns(bound);
        _session.ExecuteAsync(Arg.Any<IStatement>()).Returns(FakeRowSet.Applied(true));
        var createdAt = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        await _repository.AddAsync(new ShortUrl("abc123", "https://example.com", createdAt));

        // A ordem precisa ser a mesma das colunas do INSERT: short_code, long_url, created_at.
        var expected = new object[] { "abc123", "https://example.com", new DateTimeOffset(createdAt) };
        _statement.Received(1).Bind(Arg.Is<object[]>(values => values.SequenceEqual(expected)));
        await _session.Received(1).PrepareAsync(Arg.Is<string>(cql =>
            cql.StartsWith("INSERT INTO short_urls (short_code, long_url, created_at)")));
        await _session.Received(1).ExecuteAsync(bound);
    }

    [Fact]
    public async Task GetByShortCodeAsync_BindsShortCodeAndExecutesStatement()
    {
        var bound = new BoundStatement();
        _statement.Bind(Arg.Any<object[]>()).Returns(bound);
        _session.ExecuteAsync(Arg.Any<IStatement>()).Returns(new FakeRowSet());

        await _repository.GetByShortCodeAsync("abc123");

        var expected = new object[] { "abc123" };
        _statement.Received(1).Bind(Arg.Is<object[]>(values => values.SequenceEqual(expected)));
        await _session.Received(1).PrepareAsync(Arg.Is<string>(cql =>
            cql.StartsWith("SELECT") && cql.EndsWith("FROM short_urls WHERE short_code = ?")));
        await _session.Received(1).ExecuteAsync(bound);
    }

    [Fact]
    public async Task AddAsync_PreparesStatementOnlyOnce()
    {
        _session.ExecuteAsync(Arg.Any<IStatement>()).Returns(FakeRowSet.Applied(true));
        var shortUrl = new ShortUrl("abc123", "https://example.com", DateTime.UtcNow);

        await _repository.AddAsync(shortUrl);
        await _repository.AddAsync(shortUrl);

        await _session.Received(1).PrepareAsync(Arg.Any<string>());
    }

    [Fact]
    public async Task GetByShortCodeAsync_WhenFound_MapsRow()
    {
        var createdAt = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var row = new FakeRow(new()
        {
            ["short_code"] = "abc123",
            ["long_url"] = "https://example.com",
            ["created_at"] = createdAt
        });
        _session.ExecuteAsync(Arg.Any<IStatement>()).Returns(new FakeRowSet(row));

        var shortUrl = await _repository.GetByShortCodeAsync("abc123");

        Assert.NotNull(shortUrl);
        Assert.Equal("abc123", shortUrl.ShortCode);
        Assert.Equal("https://example.com", shortUrl.LongUrl);
        Assert.Equal(createdAt.UtcDateTime, shortUrl.CreatedAt);
    }

    [Fact]
    public async Task GetByShortCodeAsync_WhenMissing_ReturnsNull()
    {
        _session.ExecuteAsync(Arg.Any<IStatement>()).Returns(new FakeRowSet());

        Assert.Null(await _repository.GetByShortCodeAsync("missing"));
    }
}
