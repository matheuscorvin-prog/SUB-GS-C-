namespace Biblioteca.Api.Domain;

public class Aluno : Usuario
{
    public const int LimitePadrao = 3;
    public const int PrazoPadraoEmDias = 14;

    private string _rm = string.Empty;

    protected Aluno()
    {
    }

    public Aluno(string nome, string email, string rm) : base(nome, email)
    {
        Rm = rm;
    }

    public string Rm
    {
        get => _rm;
        private set => _rm = Validacao.TextoObrigatorio(value, "RM", 10);
    }

    public override int LimiteEmprestimos => LimitePadrao;

    public override int PrazoDevolucaoDias => PrazoPadraoEmDias;
}
