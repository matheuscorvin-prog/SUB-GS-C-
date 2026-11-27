using Biblioteca.Api.Domain.Excecoes;

namespace Biblioteca.Api.Domain;

public class Emprestimo
{
    protected Emprestimo()
    {
    }

    /// <summary>
    /// Cria o empréstimo e já reserva um exemplar do livro.
    /// O prazo de devolução vem do tipo de usuário (polimorfismo).
    /// </summary>
    public Emprestimo(Usuario usuario, Livro livro, DateTime dataEmprestimo)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        ArgumentNullException.ThrowIfNull(livro);

        livro.Emprestar();

        Usuario = usuario;
        UsuarioId = usuario.Id;
        Livro = livro;
        LivroId = livro.Id;
        DataEmprestimo = dataEmprestimo;
        DataPrevistaDevolucao = dataEmprestimo.AddDays(usuario.PrazoDevolucaoDias);
    }

    public int Id { get; private set; }

    public int UsuarioId { get; private set; }
    public Usuario Usuario { get; private set; } = null!;

    public int LivroId { get; private set; }
    public Livro Livro { get; private set; } = null!;

    public DateTime DataEmprestimo { get; private set; }
    public DateTime DataPrevistaDevolucao { get; private set; }
    public DateTime? DataDevolucao { get; private set; }

    public bool Devolvido => DataDevolucao.HasValue;

    /// <summary>Em atraso = ainda não devolvido e com o prazo vencido na data de referência.</summary>
    public bool EstaAtrasado(DateTime referencia) => !Devolvido && referencia > DataPrevistaDevolucao;

    public void RegistrarDevolucao(DateTime dataDevolucao)
    {
        if (Devolvido)
            throw new RegraDeNegocioException("Este empréstimo já foi devolvido.");

        DataDevolucao = dataDevolucao;
        Livro.Devolver();
    }
}
