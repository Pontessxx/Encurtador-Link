namespace Encurtador.Infra.Repositories;

public class IdBlockRepository : IIdBlockRepository
{
    private const string SequenceName = "short_url";
    private const int MaxAttempts = 10;

    private const string SelectNextIdCql =
        "SELECT next_id FROM id_sequence WHERE name = ?";

    private const string ReserveBlockCql =
        "UPDATE id_sequence SET next_id = ? WHERE name = ? IF next_id = ?";

    private readonly ISession _session;
    private PreparedStatement? _selectNextId;
    private PreparedStatement? _reserveBlock;

    public IdBlockRepository(ISession session)
    {
        _session = session;
    }

    public async Task<long> ReserveBlockAsync(int blockSize)
    {
        _selectNextId ??= await _session.PrepareAsync(SelectNextIdCql);
        _reserveBlock ??= await _session.PrepareAsync(ReserveBlockCql);

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            var nextId = await ReadNextIdAsync(_selectNextId);

            // A reserva só é aplicada se ninguém mudou o contador desde a leitura.
            var update = _reserveBlock.Bind(nextId + blockSize, SequenceName, nextId);
            var rows = await _session.ExecuteAsync(update);

            if (rows.First().GetValue<bool>("[applied]"))
                return nextId;
        }

        throw new InvalidOperationException(
            $"Could not reserve an ID block after {MaxAttempts} attempts.");
    }

    private async Task<long> ReadNextIdAsync(PreparedStatement selectNextId)
    {
        // Leitura serial: enxerga o resultado das reservas anteriores feitas com IF.
        var select = selectNextId
            .Bind(SequenceName)
            .SetConsistencyLevel(ConsistencyLevel.Serial);

        var row = (await _session.ExecuteAsync(select)).FirstOrDefault()
                  ?? throw new InvalidOperationException(
                      $"ID sequence '{SequenceName}' not found. Run db/01_tables.cql.");

        return row.GetValue<long>("next_id");
    }
}
