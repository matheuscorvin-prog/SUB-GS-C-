using Biblioteca.Api.Domain.Excecoes;

namespace Biblioteca.Api.Domain;

/// <summary>
/// Validações reaproveitadas pelas propriedades das entidades.
/// </summary>
internal static class Validacao
{
    public static string TextoObrigatorio(string? valor, string campo, int tamanhoMaximo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new RegraDeNegocioException($"{campo} é obrigatório.");

        var texto = valor.Trim();

        if (texto.Length > tamanhoMaximo)
            throw new RegraDeNegocioException($"{campo} deve ter no máximo {tamanhoMaximo} caracteres.");

        return texto;
    }

    public static int Intervalo(int valor, string campo, int minimo, int maximo)
    {
        if (valor < minimo || valor > maximo)
            throw new RegraDeNegocioException($"{campo} deve estar entre {minimo} e {maximo}.");

        return valor;
    }
}
