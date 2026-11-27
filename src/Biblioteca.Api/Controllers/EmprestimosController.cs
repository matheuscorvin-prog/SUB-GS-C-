using Biblioteca.Api.Application.Dtos;
using Biblioteca.Api.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Controllers;

[ApiController]
[Route("api/emprestimos")]
[Produces("application/json")]
public class EmprestimosController : ControllerBase
{
    private readonly IEmprestimoService _service;
    private readonly TimeProvider _relogio;

    public EmprestimosController(IEmprestimoService service, TimeProvider relogio)
    {
        _service = service;
        _relogio = relogio;
    }

    private DateTime Agora => _relogio.GetUtcNow().UtcDateTime;

    /// <summary>Lista todos os empréstimos, do mais recente para o mais antigo.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EmprestimoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<EmprestimoResponse>>> Listar(CancellationToken ct)
    {
        var emprestimos = await _service.ListarAsync(ct);
        var agora = Agora;

        return Ok(emprestimos.Select(e => e.ToResponse(agora)));
    }

    /// <summary>Busca um empréstimo pelo id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmprestimoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmprestimoResponse>> ObterPorId(int id, CancellationToken ct)
    {
        var emprestimo = await _service.ObterAsync(id, ct);
        return Ok(emprestimo.ToResponse(Agora));
    }

    /// <summary>Registra um empréstimo respeitando o limite do tipo de usuário.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(EmprestimoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmprestimoResponse>> Registrar(EmprestimoRequest request, CancellationToken ct)
    {
        var emprestimo = await _service.RegistrarEmprestimoAsync(request.UsuarioId, request.LivroId, ct);

        return CreatedAtAction(nameof(ObterPorId), new { id = emprestimo.Id }, emprestimo.ToResponse(Agora));
    }

    /// <summary>Registra a devolução de um livro.</summary>
    [HttpPut("{id:int}/devolucao")]
    [ProducesResponseType(typeof(EmprestimoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmprestimoResponse>> Devolver(int id, CancellationToken ct)
    {
        var emprestimo = await _service.RegistrarDevolucaoAsync(id, ct);
        return Ok(emprestimo.ToResponse(Agora));
    }
}
