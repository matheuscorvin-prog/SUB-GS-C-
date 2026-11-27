using Biblioteca.Api.Application.Interfaces;
using Biblioteca.Api.Domain;
using Biblioteca.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Api.Infrastructure.Repositories;

public class EmprestimoRepository : IEmprestimoRepository
{
    private readonly AppDbContext _context;

    public EmprestimoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Emprestimo>> ListarAsync(CancellationToken ct = default)
        => await _context.Emprestimos
            .AsNoTracking()
            .Include(e => e.Usuario)
            .Include(e => e.Livro)
            .OrderByDescending(e => e.DataEmprestimo)
            .ToListAsync(ct);

    public async Task<Emprestimo?> ObterPorIdAsync(int id, CancellationToken ct = default)
        => await _context.Emprestimos
            .Include(e => e.Usuario)
            .Include(e => e.Livro)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<int> ContarAtivosDoUsuarioAsync(int usuarioId, CancellationToken ct = default)
        => await _context.Emprestimos.CountAsync(e => e.UsuarioId == usuarioId && e.DataDevolucao == null, ct);

    public async Task AdicionarAsync(Emprestimo emprestimo, CancellationToken ct = default)
    {
        _context.Emprestimos.Add(emprestimo);

        // Um único SaveChanges grava o empréstimo e a baixa de estoque do livro na mesma transação.
        await _context.SaveChangesAsync(ct);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}
