namespace Encurtador.Infra.Tests.Fakes;

// Linha do Cassandra em memória: devolve o valor guardado para cada coluna.
public class FakeRow : Row
{
    private readonly Dictionary<string, object> _values;

    public FakeRow(Dictionary<string, object> values) => _values = values;

    public override T GetValue<T>(string name) => (T)_values[name];
}
