namespace Encurtador.Infra.Tests.Fakes;

// Resultado do Cassandra em memória, para testar os repositórios sem banco.
public class FakeRowSet : RowSet
{
    private readonly Row[] _rows;

    public FakeRowSet(params Row[] rows) => _rows = rows;

    public override IEnumerator<Row> GetEnumerator() => ((IEnumerable<Row>)_rows).GetEnumerator();

    public static FakeRowSet Applied(bool applied)
    {
        return new FakeRowSet(new FakeRow(new() { ["[applied]"] = applied }));
    }
}
