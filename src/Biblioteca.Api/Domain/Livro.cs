using System.Text.RegularExpressions;
using Biblioteca.Api.Domain.Excecoes;

namespace Biblioteca.Api.Domain;

public class Livro
{
    private static readonly Regex IsbnValido = new(@"^(\d{13}|\d{9}[\dX])$", RegexOptions.Compiled);

    private string _titulo = string.Empty;
    private string _autor = string.Empty;
    private string _isbn = string.Empty;
    private int _anoPublicacao;
    private int _exemplaresTotal;
    private int _exemplaresDisponiveis;

    // Usado pelo EF Core ao materializar a entidade.
    protected Livro()
    {
    }

    public Livro(string titulo, string autor, string isbn, int anoPublicacao, int exemplaresTotal)
    {
        Titulo = titulo;
        Autor = autor;
        Isbn = isbn;
        AnoPublicacao = anoPublicacao;
        ExemplaresTotal = exemplaresTotal;
        ExemplaresDisponiveis = exemplaresTotal;
    }

    public int Id { get; private set; }

    public string Titulo
    {
        get => _titulo;
        private set => _titulo = Validacao.TextoObrigatorio(value, "Título", 200);
    }

    public string Autor
    {
        get => _autor;
        private set => _autor = Validacao.TextoObrigatorio(value, "Autor", 120);
    }

    public string Isbn
    {
        get => _isbn;
        private set => _isbn = NormalizarIsbn(value);
    }

    public int AnoPublicacao
    {
        get => _anoPublicacao;
        private set => _anoPublicacao = Validacao.Intervalo(value, "Ano de publicação", 1450, DateTime.UtcNow.Year);
    }

    public int ExemplaresTotal
    {
        get => _exemplaresTotal;
        private set => _exemplaresTotal = Validacao.Intervalo(value, "Quantidade de exemplares", 1, 10_000);
    }

    public int ExemplaresDisponiveis
    {
        get => _exemplaresDisponiveis;
        private set => _exemplaresDisponiveis = Validacao.Intervalo(value, "Exemplares disponíveis", 0, 10_000);
    }

    public bool Disponivel => ExemplaresDisponiveis > 0;

    public ICollection<Emprestimo> Emprestimos { get; } = new List<Emprestimo>();

    /// <summary>Remove hífens/espaços e valida se o ISBN tem 10 ou 13 caracteres.</summary>
    public static string NormalizarIsbn(string? isbn)
    {
        var limpo = (isbn ?? string.Empty).Replace("-", "").Replace(" ", "").ToUpperInvariant();

        if (!IsbnValido.IsMatch(limpo))
            throw new RegraDeNegocioException("ISBN inválido. Informe 10 ou 13 dígitos.");

        return limpo;
    }

    public void AtualizarDados(string titulo, string autor, string isbn, int anoPublicacao, int exemplaresTotal)
    {
        var emprestados = ExemplaresTotal - ExemplaresDisponiveis;

        if (exemplaresTotal < emprestados)
            throw new RegraDeNegocioException(
                $"Não é possível reduzir para {exemplaresTotal} exemplares: {emprestados} estão emprestados no momento.");

        Titulo = titulo;
        Autor = autor;
        Isbn = isbn;
        AnoPublicacao = anoPublicacao;
        ExemplaresTotal = exemplaresTotal;
        ExemplaresDisponiveis = exemplaresTotal - emprestados;
    }

    public void Emprestar()
    {
        if (!Disponivel)
            throw new RegraDeNegocioException($"O livro \"{Titulo}\" não possui exemplares disponíveis.");

        ExemplaresDisponiveis--;
    }

    public void Devolver()
    {
        if (ExemplaresDisponiveis >= ExemplaresTotal)
            throw new RegraDeNegocioException($"Todos os exemplares de \"{Titulo}\" já estão na biblioteca.");

        ExemplaresDisponiveis++;
    }
}
