using Biblioteca.Api.Application.Interfaces;
using Biblioteca.Api.Domain;
using Biblioteca.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Api.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken ct = default)
        => await _context.Usuarios
            .AsNoTracking()
            .OrderBy(u => u.Nome)
            .ToListAsync(ct);

    public async Task<Usuario?> ObterPorIdAsync(int id, CancellationToken ct = default)
        => await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<bool> EmailExisteAsync(string email, CancellationToken ct = default)
        => await _context.Usuarios.AnyAsync(u => u.Email == email, ct);

    public async Task AdicionarAsync(Usuario usuario, CancellationToken ct = default)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync(ct);
    }

    // (c) Usuários com empréstimos em atraso: não devolvidos e com a data prevista já vencida
    public async Task<IReadOnlyList<Usuario>> ObterComEmprestimosEmAtrasoAsync(DateTime referencia, CancellationToken ct = default)
        => await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Emprestimos.Any(e => e.DataDevolucao == null && e.DataPrevistaDevolucao < referencia))
            .OrderBy(u => u.Nome)
            .ToListAsync(ct);
}
