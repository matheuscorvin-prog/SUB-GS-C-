using Biblioteca.Api.Domain;

namespace Biblioteca.Tests.Domain;

public class LimiteEmprestimoTests
{
    [Fact]
    public void Aluno_DeveTerLimiteDeTresEmprestimos()
    {
        Usuario aluno = new Aluno("Maria Souza", "maria@fiap.com.br", "RM100001");

        Assert.Equal(3, aluno.LimiteEmprestimos);
        Assert.False(aluno.AtingiuLimite(2));
        Assert.True(aluno.AtingiuLimite(3));
        Assert.True(aluno.AtingiuLimite(4));
    }

    [Fact]
    public void Professor_DeveTerLimiteDeCincoEmprestimos()
    {
        Usuario professor = new Professor("Carlos Lima", "carlos@fiap.com.br", "Engenharia de Software");

        Assert.Equal(5, professor.LimiteEmprestimos);
        Assert.False(professor.AtingiuLimite(4));
        Assert.True(professor.AtingiuLimite(5));
        Assert.True(professor.AtingiuLimite(6));
    }

    [Fact]
    public void Polimorfismo_CadaTipoDeUsuarioDefineSeuProprioLimite()
    {
        var usuarios = new Usuario[]
        {
            new Aluno("Ana", "ana@fiap.com.br", "RM100002"),
            new Professor("Bruno", "bruno@fiap.com.br", "Dados")
        };

        Assert.Equal(new[] { 3, 5 }, usuarios.Select(u => u.LimiteEmprestimos));
    }
}
