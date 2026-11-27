namespace Biblioteca.Api.Application.Dtos;

public record LivroRequest(
    string Titulo,
    string Autor,
    string Isbn,
    int AnoPublicacao,
    int ExemplaresTotal);

public record LivroResponse(
    int Id,
    string Titulo,
    string Autor,
    string Isbn,
    int AnoPublicacao,
    int ExemplaresTotal,
    int ExemplaresDisponiveis,
    bool Disponivel);

public record LivroMaisEmprestadoDto(
    int Id,
    string Titulo,
    string Autor,
    int TotalEmprestimos);
