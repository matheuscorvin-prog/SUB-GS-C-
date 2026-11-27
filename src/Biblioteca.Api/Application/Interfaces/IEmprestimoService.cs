using Biblioteca.Api.Domain;

namespace Biblioteca.Api.Application.Interfaces;

public interface IEmprestimoService
{
    Task<IReadOnlyList<Emprestimo>> ListarAsync(CancellationToken ct = default);

    Task<Emprestimo> ObterAsync(int id, CancellationToken ct = default);

    Task<Emprestimo> RegistrarEmprestimoAsync(int usuarioId, int livroId, CancellationToken ct = default);

    Task<Emprestimo> RegistrarDevolucaoAsync(int emprestimoId, CancellationToken ct = default);

    Task<IReadOnlyList<Usuario>> ObterUsuariosComAtrasoAsync(CancellationToken ct = default);
}
