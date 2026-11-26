namespace Encurtador.Infra.Repositories;

public class IdBlockRepository : IIdBlockRepository
{
    // TODO: reservar o bloco na tabela id_sequence do Cassandra.
    public Task<long> ReserveBlockAsync(int blockSize) =>
        throw new NotImplementedException();
}
