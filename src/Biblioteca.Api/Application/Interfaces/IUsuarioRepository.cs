using Biblioteca.Api.Domain;

namespace Biblioteca.Api.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken ct = default);

    Task<Usuario?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<bool> EmailExisteAsync(string email, CancellationToken ct = default);

    Task AdicionarAsync(Usuario usuario, CancellationToken ct = default);

    // Consulta LINQ (Questão 4)
    Task<IReadOnlyList<Usuario>> ObterComEmprestimosEmAtrasoAsync(DateTime referencia, CancellationToken ct = default);
}
