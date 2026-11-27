using Biblioteca.Api.Application.Services;
using Biblioteca.Api.Domain;
using Biblioteca.Api.Domain.Excecoes;
using Biblioteca.Api.Infrastructure.Data;
using Biblioteca.Api.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Tests.Services;

public class EmprestimoServiceTests
{
    private static (EmprestimoService Service, AppDbContext Context) CriarServico()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);

        var service = new EmprestimoService(
            new UsuarioRepository(context),
            new LivroRepository(context),
            new EmprestimoRepository(context),
            TimeProvider.System);

        return (service, context);
    }

    private static List<Livro> CriarLivros(AppDbContext context, int quantidade)
    {
        var livros = Enumerable.Range(1, quantidade)
            .Select(i => new Livro($"Livro {i}", "Autor Teste", $"97800000000{i:D2}", 2020, 1))
            .ToList();

        context.Livros.AddRange(livros);
        context.SaveChanges();

        return livros;
    }

    [Fact]
    public async Task Aluno_NaoPodeFazerQuartoEmprestimoAtivo()
    {
        var (service, context) = CriarServico();
        var aluno = new Aluno("Maria Souza", "maria@fiap.com.br", "RM100001");
        context.Usuarios.Add(aluno);
        context.SaveChanges();
        var livros = CriarLivros(context, 4);

        for (var i = 0; i < 3; i++)
            await service.RegistrarEmprestimoAsync(aluno.Id, livros[i].Id);

        var erro = await Assert.ThrowsAsync<RegraDeNegocioException>(
            () => service.RegistrarEmprestimoAsync(aluno.Id, livros[3].Id));

        Assert.Contains("limite de 3", erro.Message);
    }

    [Fact]
    public async Task Professor_PodeFazerCincoEmprestimosEBarraOSexto()
    {
        var (service, context) = CriarServico();
        var professor = new Professor("Carlos Lima", "carlos@fiap.com.br", "Dados");
        context.Usuarios.Add(professor);
        context.SaveChanges();
        var livros = CriarLivros(context, 6);

        for (var i = 0; i < 5; i++)
            await service.RegistrarEmprestimoAsync(professor.Id, livros[i].Id);

        await Assert.ThrowsAsync<RegraDeNegocioException>(
            () => service.RegistrarEmprestimoAsync(professor.Id, livros[5].Id));
    }

    [Fact]
    public async Task Devolucao_LiberaOLimiteEReporOExemplar()
    {
        var (service, context) = CriarServico();
        var aluno = new Aluno("Maria Souza", "maria@fiap.com.br", "RM100001");
        context.Usuarios.Add(aluno);
        context.SaveChanges();
        var livros = CriarLivros(context, 4);

        var primeiro = await service.RegistrarEmprestimoAsync(aluno.Id, livros[0].Id);
        await service.RegistrarEmprestimoAsync(aluno.Id, livros[1].Id);
        await service.RegistrarEmprestimoAsync(aluno.Id, livros[2].Id);

        await service.RegistrarDevolucaoAsync(primeiro.Id);

        Assert.Equal(1, livros[0].ExemplaresDisponiveis);
        await service.RegistrarEmprestimoAsync(aluno.Id, livros[3].Id);
    }

    [Fact]
    public async Task Emprestimo_ComUsuarioOuLivroInexistente_DeveLancarNaoEncontrado()
    {
        var (service, context) = CriarServico();
        var livros = CriarLivros(context, 1);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(
            () => service.RegistrarEmprestimoAsync(999, livros[0].Id));
    }
}
