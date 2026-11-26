namespace Encurtador.Infra.Tests.Repositories;

public class IdBlockRepositoryTests
{
    private readonly ISession _session = Substitute.For<ISession>();
    private readonly PreparedStatement _select = Substitute.For<PreparedStatement>();
    private readonly PreparedStatement _update = Substitute.For<PreparedStatement>();
    private readonly BoundStatement _boundSelect = new();
    private readonly BoundStatement _boundUpdate = new();
    private readonly IdBlockRepository _repository;

    public IdBlockRepositoryTests()
    {
        _select.Bind(Arg.Any<object[]>()).Returns(_boundSelect);
        _update.Bind(Arg.Any<object[]>()).Returns(_boundUpdate);
        _session.PrepareAsync(Arg.Is<string>(cql => cql.StartsWith("SELECT"))).Returns(_select);
        _session.PrepareAsync(Arg.Is<string>(cql => cql.StartsWith("UPDATE"))).Returns(_update);
        _repository = new IdBlockRepository(_session);
    }

    [Fact]
    public async Task ReserveBlockAsync_WhenApplied_ReturnsFirstIdOfBlock()
    {
        _session.ExecuteAsync(_boundSelect).Returns(NextId(5000));
        _session.ExecuteAsync(_boundUpdate).Returns(FakeRowSet.Applied(true));

        Assert.Equal(5000, await _repository.ReserveBlockAsync(1000));

        _update.Received(1).Bind(Arg.Is<object[]>(
            v => v.SequenceEqual(new object[] { 6000L, "short_url", 5000L })));
        Assert.Equal(ConsistencyLevel.Serial, _boundSelect.ConsistencyLevel);
    }

    [Fact]
    public async Task ReserveBlockAsync_WhenCounterChanged_ReadsAgain()
    {
        _session.ExecuteAsync(_boundSelect).Returns(NextId(1), NextId(1001));
        _session.ExecuteAsync(_boundUpdate)
            .Returns(FakeRowSet.Applied(false), FakeRowSet.Applied(true));

        Assert.Equal(1001, await _repository.ReserveBlockAsync(1000));
    }

    [Fact]
    public async Task ReserveBlockAsync_AfterTenFailedAttempts_Throws()
    {
        _session.ExecuteAsync(_boundSelect).Returns(NextId(1));
        _session.ExecuteAsync(_boundUpdate).Returns(FakeRowSet.Applied(false));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _repository.ReserveBlockAsync(1000));

        await _session.Received(10).ExecuteAsync(_boundUpdate);
    }

    [Fact]
    public async Task ReserveBlockAsync_WhenSequenceIsMissing_Throws()
    {
        _session.ExecuteAsync(_boundSelect).Returns(new FakeRowSet());

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _repository.ReserveBlockAsync(1000));

        Assert.Contains("not found", exception.Message);
    }

    private static RowSet NextId(long value)
    {
        return new FakeRowSet(new FakeRow(new() { ["next_id"] = value }));
    }
}
