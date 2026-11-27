using Biblioteca.Api.Application.Dtos;
using Biblioteca.Api.Domain;

namespace Biblioteca.Api.Application.Interfaces;

public interface ILivroRepository
{
    Task<IReadOnlyList<Livro>> ListarAsync(CancellationToken ct = default);

    /// <summary>Retorna o livro rastreado pelo contexto (pronto para ser alterado).</summary>
    Task<Livro?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<bool> IsbnExisteAsync(string isbn, int? ignorarId, CancellationToken ct = default);

    Task<bool> PossuiEmprestimosAsync(int livroId, CancellationToken ct = default);

    Task AdicionarAsync(Livro livro, CancellationToken ct = default);

    /// <summary>Persiste as alterações feitas em um livro obtido por <see cref="ObterPorIdAsync"/>.</summary>
    Task AtualizarAsync(Livro livro, CancellationToken ct = default);

    Task RemoverAsync(Livro livro, CancellationToken ct = default);

    // Consultas LINQ (Questão 4)
    Task<IReadOnlyList<Livro>> ObterDisponiveisPorAutorAsync(string autor, CancellationToken ct = default);

    Task<IReadOnlyList<LivroMaisEmprestadoDto>> ObterMaisEmprestadosAsync(int quantidade = 3, CancellationToken ct = default);
}
