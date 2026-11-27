namespace Biblioteca.Api.Domain;

public class Professor : Usuario
{
    public const int LimitePadrao = 5;
    public const int PrazoPadraoEmDias = 30;

    private string _departamento = string.Empty;

    protected Professor()
    {
    }

    public Professor(string nome, string email, string departamento) : base(nome, email)
    {
        Departamento = departamento;
    }

    public string Departamento
    {
        get => _departamento;
        private set => _departamento = Validacao.TextoObrigatorio(value, "Departamento", 100);
    }

    public override int LimiteEmprestimos => LimitePadrao;

    public override int PrazoDevolucaoDias => PrazoPadraoEmDias;
}
