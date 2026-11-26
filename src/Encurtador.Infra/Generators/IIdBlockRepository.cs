namespace Encurtador.Infra.Generators;

public interface IIdBlockRepository
{
    /// <summary>
    /// Reserva um bloco de IDs e devolve o primeiro número dele.
    /// </summary>
    Task<long> ReserveBlockAsync(int blockSize);
}
