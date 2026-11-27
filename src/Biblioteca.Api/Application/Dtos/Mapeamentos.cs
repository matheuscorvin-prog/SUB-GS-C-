using Biblioteca.Api.Domain;

namespace Biblioteca.Api.Application.Dtos;

public static class Mapeamentos
{
    public static LivroResponse ToResponse(this Livro livro) => new(
        livro.Id,
        livro.Titulo,
        livro.Autor,
        livro.Isbn,
        livro.AnoPublicacao,
        livro.ExemplaresTotal,
        livro.ExemplaresDisponiveis,
        livro.Disponivel);

    public static UsuarioResponse ToResponse(this Usuario usuario) => usuario switch
    {
        Aluno aluno => new UsuarioResponse(
            aluno.Id, "Aluno", aluno.Nome, aluno.Email, aluno.Rm, null,
            aluno.LimiteEmprestimos, aluno.DataCadastro),

        Professor professor => new UsuarioResponse(
            professor.Id, "Professor", professor.Nome, professor.Email, null, professor.Departamento,
            professor.LimiteEmprestimos, professor.DataCadastro),

        _ => throw new InvalidOperationException($"Tipo de usuário não suportado: {usuario.GetType().Name}")
    };

    public static EmprestimoResponse ToResponse(this Emprestimo emprestimo, DateTime agora) => new(
        emprestimo.Id,
        emprestimo.UsuarioId,
        emprestimo.Usuario.Nome,
        emprestimo.LivroId,
        emprestimo.Livro.Titulo,
        emprestimo.DataEmprestimo,
        emprestimo.DataPrevistaDevolucao,
        emprestimo.DataDevolucao,
        emprestimo.EstaAtrasado(agora));
}
