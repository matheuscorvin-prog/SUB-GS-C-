namespace Biblioteca.Api.Application.Dtos;

public record EmprestimoRequest(int UsuarioId, int LivroId);

public record EmprestimoResponse(
    int Id,
    int UsuarioId,
    string NomeUsuario,
    int LivroId,
    string TituloLivro,
    DateTime DataEmprestimo,
    DateTime DataPrevistaDevolucao,
    DateTime? DataDevolucao,
    bool Atrasado);
