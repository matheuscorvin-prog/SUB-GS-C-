using Biblioteca.Api.Application.Dtos;
using Biblioteca.Api.Application.Interfaces;
using Biblioteca.Api.Domain;
using Biblioteca.Api.Domain.Excecoes;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Controllers;

[ApiController]
[Route("api/livros")]
[Produces("application/json")]
public class LivrosController : ControllerBase
{
    private readonly ILivroRepository _livros;

    public LivrosController(ILivroRepository livros)
    {
        _livros = livros;
    }

    /// <summary>Lista todos os livros.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LivroResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LivroResponse>>> Listar(CancellationToken ct)
    {
        var livros = await _livros.ListarAsync(ct);
        return Ok(livros.Select(l => l.ToResponse()));
    }

    /// <summary>Busca um livro pelo id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LivroResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivroResponse>> ObterPorId(int id, CancellationToken ct)
    {
        var livro = await _livros.ObterPorIdAsync(id, ct)
                    ?? throw new RecursoNaoEncontradoException("Livro", id);

        return Ok(livro.ToResponse());
    }

    /// <summary>Livros com exemplares disponíveis de um autor (consulta LINQ a).</summary>
    [HttpGet("disponiveis")]
    [ProducesResponseType(typeof(IEnumerable<LivroResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LivroResponse>>> DisponiveisPorAutor([FromQuery] string autor, CancellationToken ct)
    {
        var livros = await _livros.ObterDisponiveisPorAutorAsync(autor, ct);
        return Ok(livros.Select(l => l.ToResponse()));
    }

    /// <summary>Livros mais emprestados (consulta LINQ b). Por padrão, os 3 primeiros.</summary>
    [HttpGet("mais-emprestados")]
    [ProducesResponseType(typeof(IEnumerable<LivroMaisEmprestadoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<LivroMaisEmprestadoDto>>> MaisEmprestados([FromQuery] int quantidade = 3, CancellationToken ct = default)
    {
        if (quantidade is < 1 or > 50)
            throw new RegraDeNegocioException("A quantidade deve estar entre 1 e 50.");

        return Ok(await _livros.ObterMaisEmprestadosAsync(quantidade, ct));
    }

    /// <summary>Cadastra um livro.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(LivroResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LivroResponse>> Criar(LivroRequest request, CancellationToken ct)
    {
        var livro = new Livro(request.Titulo, request.Autor, request.Isbn, request.AnoPublicacao, request.ExemplaresTotal);

        if (await _livros.IsbnExisteAsync(livro.Isbn, null, ct))
            throw new RegraDeNegocioException("Já existe um livro cadastrado com este ISBN.");

        await _livros.AdicionarAsync(livro, ct);

        return CreatedAtAction(nameof(ObterPorId), new { id = livro.Id }, livro.ToResponse());
    }

    /// <summary>Atualiza os dados de um livro.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(LivroResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivroResponse>> Atualizar(int id, LivroRequest request, CancellationToken ct)
    {
        var livro = await _livros.ObterPorIdAsync(id, ct)
                    ?? throw new RecursoNaoEncontradoException("Livro", id);

        livro.AtualizarDados(request.Titulo, request.Autor, request.Isbn, request.AnoPublicacao, request.ExemplaresTotal);

        if (await _livros.IsbnExisteAsync(livro.Isbn, id, ct))
            throw new RegraDeNegocioException("Já existe outro livro cadastrado com este ISBN.");

        await _livros.AtualizarAsync(livro, ct);

        return Ok(livro.ToResponse());
    }

    /// <summary>Remove um livro que nunca foi emprestado.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
    {
        var livro = await _livros.ObterPorIdAsync(id, ct)
                    ?? throw new RecursoNaoEncontradoException("Livro", id);

        if (await _livros.PossuiEmprestimosAsync(id, ct))
            throw new RegraDeNegocioException("Não é possível excluir um livro que possui histórico de empréstimos.");

        await _livros.RemoverAsync(livro, ct);

        return NoContent();
    }
}
