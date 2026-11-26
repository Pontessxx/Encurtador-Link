namespace Encurtador.Infra.Tests.Generators;

public class IdGeneratorTests
{
    private readonly IIdBlockRepository _repository = Substitute.For<IIdBlockRepository>();

    [Fact]
    public async Task NextAsync_ReservesOneBlockAndReturnsSequentialIds()
    {
        _repository.ReserveBlockAsync(1000).Returns(5000L);
        var generator = new IdGenerator(_repository);

        Assert.Equal(5000, await generator.NextAsync());
        Assert.Equal(5001, await generator.NextAsync());
        Assert.Equal(5002, await generator.NextAsync());
        await _repository.Received(1).ReserveBlockAsync(1000);
    }

    [Fact]
    public async Task NextAsync_WhenBlockEnds_ReservesAnother()
    {
        _repository.ReserveBlockAsync(1000).Returns(1L, 9001L);
        var generator = new IdGenerator(_repository);

        long last = 0;
        for (var i = 0; i < 1000; i++)
            last = await generator.NextAsync();

        Assert.Equal(1000, last);
        Assert.Equal(9001, await generator.NextAsync());
        await _repository.Received(2).ReserveBlockAsync(1000);
    }

    [Fact]
    public async Task NextAsync_WithConcurrentCalls_NeverRepeatsIds()
    {
        long nextBlock = 0;
        _repository.ReserveBlockAsync(1000).Returns(async _ =>
        {
            await Task.Yield();
            return Interlocked.Add(ref nextBlock, 1000) - 1000;
        });
        var generator = new IdGenerator(_repository);

        var ids = await Task.WhenAll(
            Enumerable.Range(0, 2500).Select(_ => Task.Run(generator.NextAsync)));

        Assert.Equal(2500, ids.Distinct().Count());
        await _repository.Received(3).ReserveBlockAsync(1000);
    }

    [Fact]
    public async Task NextAsync_WhenReservationFails_ReleasesLockAndTriesAgain()
    {
        _repository.ReserveBlockAsync(1000).Returns(
            _ => Task.FromException<long>(new InvalidOperationException()),
            _ => Task.FromResult(10L));
        var generator = new IdGenerator(_repository);

        await Assert.ThrowsAsync<InvalidOperationException>(generator.NextAsync);

        Assert.Equal(10, await generator.NextAsync().WaitAsync(TimeSpan.FromSeconds(5)));
    }
}
