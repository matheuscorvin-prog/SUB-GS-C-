using Biblioteca.Api.Domain.Excecoes;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Middleware;

/// <summary>
/// Converte exceções de domínio em respostas HTTP padronizadas (ProblemDetails):
/// RecursoNaoEncontradoException -> 404, RegraDeNegocioException -> 400.
/// Qualquer outra exceção segue para o tratamento padrão (500).
/// </summary>
public class ApiExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        int status;
        string titulo;

        switch (exception)
        {
            case RecursoNaoEncontradoException:
                status = StatusCodes.Status404NotFound;
                titulo = "Recurso não encontrado";
                break;

            case RegraDeNegocioException:
                status = StatusCodes.Status400BadRequest;
                titulo = "Requisição inválida";
                break;

            default:
                _logger.LogError(exception, "Erro não tratado ao processar {Metodo} {Caminho}",
                    httpContext.Request.Method, httpContext.Request.Path);
                return false;
        }

        var problema = new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = exception.Message
        };

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problema, cancellationToken);

        return true;
    }
}
