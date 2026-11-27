using Biblioteca.Api.Application.Dtos;
using Biblioteca.Api.Application.Interfaces;
using Biblioteca.Api.Domain;
using Biblioteca.Api.Domain.Excecoes;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
[Produces("application/json")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IEmprestimoService _emprestimos;

    public UsuariosController(IUsuarioRepository usuarios, IEmprestimoService emprestimos)
    {
        _usuarios = usuarios;
        _emprestimos = emprestimos;
    }

    /// <summary>Lista todos os usuários (alunos e professores).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UsuarioResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UsuarioResponse>>> Listar(CancellationToken ct)
    {
        var usuarios = await _usuarios.ListarAsync(ct);
        return Ok(usuarios.Select(u => u.ToResponse()));
    }

    /// <summary>Busca um usuário pelo id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioResponse>> ObterPorId(int id, CancellationToken ct)
    {
        var usuario = await _usuarios.ObterPorIdAsync(id, ct)
                      ?? throw new RecursoNaoEncontradoException("Usuário", id);

        return Ok(usuario.ToResponse());
    }

    /// <summary>Usuários com empréstimos em atraso (consulta LINQ c).</summary>
    [HttpGet("em-atraso")]
    [ProducesResponseType(typeof(IEnumerable<UsuarioResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UsuarioResponse>>> EmAtraso(CancellationToken ct)
    {
        var usuarios = await _emprestimos.ObterUsuariosComAtrasoAsync(ct);
        return Ok(usuarios.Select(u => u.ToResponse()));
    }

    /// <summary>Cadastra um aluno ou professor.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsuarioResponse>> Criar(UsuarioRequest request, CancellationToken ct)
    {
        Usuario usuario = request.Tipo.Trim().ToLowerInvariant() switch
        {
            "aluno" => new Aluno(request.Nome, request.Email, request.Rm ?? string.Empty),
            "professor" => new Professor(request.Nome, request.Email, request.Departamento ?? string.Empty),
            _ => throw new RegraDeNegocioException("Tipo de usuário inválido. Use \"Aluno\" ou \"Professor\".")
        };

        if (await _usuarios.EmailExisteAsync(usuario.Email, ct))
            throw new RegraDeNegocioException("Já existe um usuário cadastrado com este e-mail.");

        await _usuarios.AdicionarAsync(usuario, ct);

        return CreatedAtAction(nameof(ObterPorId), new { id = usuario.Id }, usuario.ToResponse());
    }
}
