namespace Encurtador.Infra.Generators;

public class ShortCodeGenerator : IShortCodeGenerator
{
    private readonly IdGenerator _idGenerator;
    private readonly IHashids _hashids;

    public ShortCodeGenerator(IdGenerator idGenerator, IHashids hashids)
    {
        _idGenerator = idGenerator;
        _hashids = hashids;
    }

    public async Task<string> GenerateAsync()
    {
        var id = await _idGenerator.NextAsync();
        return _hashids.EncodeLong(id);
    }
}
