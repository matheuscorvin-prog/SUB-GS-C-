using Biblioteca.Api.Domain;

namespace Biblioteca.Api.Application.Interfaces;

public interface IEmprestimoRepository
{
    Task<IReadOnlyList<Emprestimo>> ListarAsync(CancellationToken ct = default);

    /// <summary>Retorna o empréstimo com Usuario e Livro carregados.</summary>
    Task<Emprestimo?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<int> ContarAtivosDoUsuarioAsync(int usuarioId, CancellationToken ct = default);

    /// <summary>Grava o empréstimo e as alterações pendentes (ex.: exemplares do livro) na mesma transação.</summary>
    Task AdicionarAsync(Emprestimo emprestimo, CancellationToken ct = default);

    Task SalvarAlteracoesAsync(CancellationToken ct = default);
}
