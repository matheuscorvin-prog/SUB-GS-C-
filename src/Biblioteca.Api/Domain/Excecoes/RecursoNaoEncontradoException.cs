namespace Biblioteca.Api.Domain.Excecoes;

/// <summary>
/// Lançada quando um registro procurado não existe. Na API é traduzida para HTTP 404.
/// </summary>
public class RecursoNaoEncontradoException : Exception
{
    public RecursoNaoEncontradoException(string recurso, object id)
        : base($"{recurso} com id {id} não foi encontrado.")
    {
    }
}
