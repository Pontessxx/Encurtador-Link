namespace Encurtador.Infra.Tests.Generators;

public class ShortCodeGeneratorTests
{
    [Fact]
    public async Task GenerateAsync_EncodesSequentialIds()
    {
        var repository = Substitute.For<IIdBlockRepository>();
        repository.ReserveBlockAsync(Arg.Any<int>()).Returns(42L);
        var hashids = new Hashids("test-secret");
        var generator = new ShortCodeGenerator(new IdGenerator(repository), hashids);

        var first = await generator.GenerateAsync();
        var second = await generator.GenerateAsync();

        Assert.Equal(42L, Assert.Single(hashids.DecodeLong(first)));
        Assert.Equal(43L, Assert.Single(hashids.DecodeLong(second)));
        Assert.NotEqual(first, second);
    }
}
