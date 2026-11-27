using Biblioteca.Api.Domain;
using Biblioteca.Api.Domain.Excecoes;

namespace Biblioteca.Tests.Domain;

public class LivroTests
{
    [Fact]
    public void Emprestar_SemExemplarDisponivel_DeveLancarExcecao()
    {
        var livro = new Livro("Domain-Driven Design", "Eric Evans", "9780321125217", 2003, 1);
        livro.Emprestar();

        Assert.False(livro.Disponivel);
        Assert.Throws<RegraDeNegocioException>(() => livro.Emprestar());
    }

    [Theory]
    [InlineData("", "Autor", "9780321125217", 2003, 1)]
    [InlineData("Titulo", " ", "9780321125217", 2003, 1)]
    [InlineData("Titulo", "Autor", "123", 2003, 1)]
    [InlineData("Titulo", "Autor", "9780321125217", 1200, 1)]
    [InlineData("Titulo", "Autor", "9780321125217", 2003, 0)]
    public void Construtor_ComDadosInvalidos_DeveLancarExcecao(
        string titulo, string autor, string isbn, int ano, int exemplares)
    {
        Assert.Throws<RegraDeNegocioException>(() => new Livro(titulo, autor, isbn, ano, exemplares));
    }

    [Fact]
    public void Isbn_DeveSerNormalizadoSemHifens()
    {
        var livro = new Livro("Refactoring", "Martin Fowler", "978-0-13-475759-9", 2018, 1);

        Assert.Equal("9780134757599", livro.Isbn);
    }

    [Fact]
    public void AtualizarDados_ReduzindoExemplaresAbaixoDosEmprestados_DeveLancarExcecao()
    {
        var livro = new Livro("Refactoring", "Martin Fowler", "9780134757599", 2018, 3);
        livro.Emprestar();
        livro.Emprestar();

        Assert.Throws<RegraDeNegocioException>(
            () => livro.AtualizarDados("Refactoring", "Martin Fowler", "9780134757599", 2018, 1));
    }
}
