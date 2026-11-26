namespace Encurtador.Application.Interfaces;

public interface IShortCodeGenerator
{
    Task<string> GenerateAsync();
}
