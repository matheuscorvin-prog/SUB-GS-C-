using Biblioteca.Api.Application.Dtos;
using Biblioteca.Api.Application.Interfaces;
using Biblioteca.Api.Domain;
using Biblioteca.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Api.Infrastructure.Repositories;

public class LivroRepository : ILivroRepository
{
    private readonly AppDbContext _context;

    public LivroRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Livro>> ListarAsync(CancellationToken ct = default)
        => await _context.Livros
            .AsNoTracking()
            .OrderBy(l => l.Titulo)
            .ToListAsync(ct);

    public async Task<Livro?> ObterPorIdAsync(int id, CancellationToken ct = default)
        => await _context.Livros.FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<bool> IsbnExisteAsync(string isbn, int? ignorarId, CancellationToken ct = default)
        => await _context.Livros.AnyAsync(l => l.Isbn == isbn && (ignorarId == null || l.Id != ignorarId), ct);

    public async Task<bool> PossuiEmprestimosAsync(int livroId, CancellationToken ct = default)
        => await _context.Emprestimos.AnyAsync(e => e.LivroId == livroId, ct);

    public async Task AdicionarAsync(Livro livro, CancellationToken ct = default)
    {
        _context.Livros.Add(livro);
        await _context.SaveChangesAsync(ct);
    }

    public async Task AtualizarAsync(Livro livro, CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public async Task RemoverAsync(Livro livro, CancellationToken ct = default)
    {
        _context.Livros.Remove(livro);
        await _context.SaveChangesAsync(ct);
    }

    // (a) Livros disponíveis de um autor
    public async Task<IReadOnlyList<Livro>> ObterDisponiveisPorAutorAsync(string autor, CancellationToken ct = default)
        => await _context.Livros
            .AsNoTracking()
            .Where(l => l.Autor.Contains(autor) && l.ExemplaresDisponiveis > 0)
            .OrderBy(l => l.Titulo)
            .ToListAsync(ct);

    // (b) Os livros mais emprestados (por padrão, os 3 primeiros)
    public async Task<IReadOnlyList<LivroMaisEmprestadoDto>> ObterMaisEmprestadosAsync(int quantidade = 3, CancellationToken ct = default)
        => await _context.Livros
            .AsNoTracking()
            .Where(l => l.Emprestimos.Any())
            .OrderByDescending(l => l.Emprestimos.Count)
            .ThenBy(l => l.Titulo)
            .Take(quantidade)
            .Select(l => new LivroMaisEmprestadoDto(l.Id, l.Titulo, l.Autor, l.Emprestimos.Count))
            .ToListAsync(ct);
}
