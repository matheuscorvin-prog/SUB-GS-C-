using System.Net.Mail;
using Biblioteca.Api.Domain.Excecoes;

namespace Biblioteca.Api.Domain;

public abstract class Usuario
{
    private string _nome = string.Empty;
    private string _email = string.Empty;

    protected Usuario()
    {
    }

    protected Usuario(string nome, string email)
    {
        Nome = nome;
        Email = email;
        DataCadastro = DateTime.UtcNow;
    }

    public int Id { get; private set; }

    public string Nome
    {
        get => _nome;
        private set => _nome = Validacao.TextoObrigatorio(value, "Nome", 120);
    }

    public string Email
    {
        get => _email;
        private set
        {
            var email = Validacao.TextoObrigatorio(value, "E-mail", 150);

            if (!MailAddress.TryCreate(email, out var endereco) || endereco.Address != email)
                throw new RegraDeNegocioException("E-mail inválido.");

            _email = email.ToLowerInvariant();
        }
    }

    public DateTime DataCadastro { get; private set; }

    /// <summary>Quantidade máxima de empréstimos ativos. Cada tipo de usuário define o seu.</summary>
    public abstract int LimiteEmprestimos { get; }

    /// <summary>Prazo (em dias) para devolução de um livro.</summary>
    public abstract int PrazoDevolucaoDias { get; }

    public ICollection<Emprestimo> Emprestimos { get; } = new List<Emprestimo>();

    public bool AtingiuLimite(int emprestimosAtivos) => emprestimosAtivos >= LimiteEmprestimos;
}
