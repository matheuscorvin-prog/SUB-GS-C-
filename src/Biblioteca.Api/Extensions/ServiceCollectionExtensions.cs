using Biblioteca.Api.Application.Interfaces;
using Biblioteca.Api.Application.Services;
using Biblioteca.Api.Infrastructure.Data;
using Biblioteca.Api.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Api.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>Registra DbContext (MySQL), repositórios e serviços no container de injeção de dependência.</summary>
    public static IServiceCollection AddBiblioteca(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BibliotecaDb")
            ?? throw new InvalidOperationException("A connection string 'BibliotecaDb' não foi configurada.");

        // Versão informada manualmente para não precisar abrir conexão só para descobrir o servidor.
        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36))));

        services.AddSingleton(TimeProvider.System);

        services.AddScoped<ILivroRepository, LivroRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IEmprestimoRepository, EmprestimoRepository>();
        services.AddScoped<IEmprestimoService, EmprestimoService>();

        return services;
    }
}
