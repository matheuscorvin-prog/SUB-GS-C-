namespace Biblioteca.Api.Application.Dtos;

/// <summary>
/// Tipo aceito: "Aluno" (exige Rm) ou "Professor" (exige Departamento).
/// </summary>
public record UsuarioRequest(
    string Tipo,
    string Nome,
    string Email,
    string? Rm,
    string? Departamento);

public record UsuarioResponse(
    int Id,
    string Tipo,
    string Nome,
    string Email,
    string? Rm,
    string? Departamento,
    int LimiteEmprestimos,
    DateTime DataCadastro);
