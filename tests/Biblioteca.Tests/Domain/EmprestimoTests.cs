using Biblioteca.Api.Domain;
using Biblioteca.Api.Domain.Excecoes;

namespace Biblioteca.Tests.Domain;

public class EmprestimoTests
{
    private static readonly DateTime Inicio = new(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

    private static Livro NovoLivro() => new("Clean Code", "Robert C. Martin", "9780132350884", 2008, 2);

    private static Aluno NovoAluno() => new("Maria Souza", "maria@fiap.com.br", "RM100001");

    [Fact]
    public void Emprestimo_NaoDevolvidoComPrazoVencido_DeveEstarAtrasado()
    {
        var aluno = NovoAluno();
        var emprestimo = new Emprestimo(aluno, NovoLivro(), Inicio);

        var referencia = Inicio.AddDays(aluno.PrazoDevolucaoDias + 1);

        Assert.True(emprestimo.EstaAtrasado(referencia));
    }

    [Fact]
    public void Emprestimo_DentroDoPrazo_NaoDeveEstarAtrasado()
    {
        var aluno = NovoAluno();
        var emprestimo = new Emprestimo(aluno, NovoLivro(), Inicio);

        Assert.False(emprestimo.EstaAtrasado(Inicio.AddDays(aluno.PrazoDevolucaoDias - 1)));
        Assert.False(emprestimo.EstaAtrasado(emprestimo.DataPrevistaDevolucao));
    }

    [Fact]
    public void Emprestimo_JaDevolvido_NaoDeveEstarAtrasado()
    {
        var aluno = NovoAluno();
        var emprestimo = new Emprestimo(aluno, NovoLivro(), Inicio);

        emprestimo.RegistrarDevolucao(Inicio.AddDays(aluno.PrazoDevolucaoDias + 5));

        Assert.False(emprestimo.EstaAtrasado(Inicio.AddDays(aluno.PrazoDevolucaoDias + 30)));
    }

    [Fact]
    public void Emprestimo_DeveUsarPrazoDeAcordoComOTipoDeUsuario()
    {
        var emprestimoAluno = new Emprestimo(NovoAluno(), NovoLivro(), Inicio);
        var emprestimoProfessor = new Emprestimo(
            new Professor("Carlos Lima", "carlos@fiap.com.br", "Dados"), NovoLivro(), Inicio);

        Assert.Equal(Inicio.AddDays(14), emprestimoAluno.DataPrevistaDevolucao);
        Assert.Equal(Inicio.AddDays(30), emprestimoProfessor.DataPrevistaDevolucao);
    }

    [Fact]
    public void Emprestimo_DeveBaixarEDevolverExemplarDoLivro()
    {
        var livro = NovoLivro();
        var emprestimo = new Emprestimo(NovoAluno(), livro, Inicio);

        Assert.Equal(1, livro.ExemplaresDisponiveis);

        emprestimo.RegistrarDevolucao(Inicio.AddDays(3));

        Assert.Equal(2, livro.ExemplaresDisponiveis);
    }

    [Fact]
    public void Devolucao_RegistradaDuasVezes_DeveLancarExcecao()
    {
        var emprestimo = new Emprestimo(NovoAluno(), NovoLivro(), Inicio);
        emprestimo.RegistrarDevolucao(Inicio.AddDays(2));

        Assert.Throws<RegraDeNegocioException>(() => emprestimo.RegistrarDevolucao(Inicio.AddDays(3)));
    }
}
