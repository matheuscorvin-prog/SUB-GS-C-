namespace Biblioteca.Api.Domain.Excecoes;

/// <summary>
/// Lançada quando uma regra do domínio é violada (dado inválido, limite excedido etc.).
/// Na API é traduzida para HTTP 400.
/// </summary>
public class RegraDeNegocioException : Exception
{
    public RegraDeNegocioException(string mensagem) : base(mensagem)
    {
    }
}
