using Biblioteca.Api.Application.Interfaces;
using Biblioteca.Api.Domain;
using Biblioteca.Api.Domain.Excecoes;

namespace Biblioteca.Api.Application.Services;

public class EmprestimoService : IEmprestimoService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly ILivroRepository _livros;
    private readonly IEmprestimoRepository _emprestimos;
    private readonly TimeProvider _relogio;

    public EmprestimoService(
        IUsuarioRepository usuarios,
        ILivroRepository livros,
        IEmprestimoRepository emprestimos,
        TimeProvider relogio)
    {
        _usuarios = usuarios;
        _livros = livros;
        _emprestimos = emprestimos;
        _relogio = relogio;
    }

    public Task<IReadOnlyList<Emprestimo>> ListarAsync(CancellationToken ct = default)
        => _emprestimos.ListarAsync(ct);

    public async Task<Emprestimo> ObterAsync(int id, CancellationToken ct = default)
        => await _emprestimos.ObterPorIdAsync(id, ct)
           ?? throw new RecursoNaoEncontradoException("Empréstimo", id);

    public async Task<Emprestimo> RegistrarEmprestimoAsync(int usuarioId, int livroId, CancellationToken ct = default)
    {
        var usuario = await _usuarios.ObterPorIdAsync(usuarioId, ct)
                      ?? throw new RecursoNaoEncontradoException("Usuário", usuarioId);

        var livro = await _livros.ObterPorIdAsync(livroId, ct)
                    ?? throw new RecursoNaoEncontradoException("Livro", livroId);

        var ativos = await _emprestimos.ContarAtivosDoUsuarioAsync(usuarioId, ct);

        // O limite vem de cada subclasse de Usuario (Aluno = 3, Professor = 5).
        if (usuario.AtingiuLimite(ativos))
            throw new RegraDeNegocioException(
                $"{usuario.Nome} já atingiu o limite de {usuario.LimiteEmprestimos} empréstimos ativos.");

        var emprestimo = new Emprestimo(usuario, livro, _relogio.GetUtcNow().UtcDateTime);

        await _emprestimos.AdicionarAsync(emprestimo, ct);

        return emprestimo;
    }

    public async Task<Emprestimo> RegistrarDevolucaoAsync(int emprestimoId, CancellationToken ct = default)
    {
        var emprestimo = await ObterAsync(emprestimoId, ct);

        emprestimo.RegistrarDevolucao(_relogio.GetUtcNow().UtcDateTime);

        await _emprestimos.SalvarAlteracoesAsync(ct);

        return emprestimo;
    }

    public Task<IReadOnlyList<Usuario>> ObterUsuariosComAtrasoAsync(CancellationToken ct = default)
        => _usuarios.ObterComEmprestimosEmAtrasoAsync(_relogio.GetUtcNow().UtcDateTime, ct);
}
