namespace Encurtador.Infra.Generators;

// Precisa ser singleton: o bloco reservado fica em memória.
public class IdGenerator
{
    private const int BlockSize = 1000;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly IIdBlockRepository _idBlockRepository;
    private long _next;
    private long _end;

    public IdGenerator(IIdBlockRepository idBlockRepository)
    {
        _idBlockRepository = idBlockRepository;
    }

    public async Task<long> NextAsync()
    {
        await _lock.WaitAsync();
        try
        {
            if (_next == _end)
            {
                _next = await _idBlockRepository.ReserveBlockAsync(BlockSize);
                _end = _next + BlockSize;
            }

            return _next++;
        }
        finally
        {
            _lock.Release();
        }
    }
}
