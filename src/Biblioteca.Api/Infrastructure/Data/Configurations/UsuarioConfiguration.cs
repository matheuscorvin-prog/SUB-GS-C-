using Biblioteca.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Biblioteca.Api.Infrastructure.Data.Configurations;

/// <summary>
/// Aluno e Professor ficam na mesma tabela (TPH), diferenciados pela coluna "Tipo".
/// </summary>
public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nome).IsRequired().HasMaxLength(120);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(150);
        builder.Property(u => u.DataCadastro);

        builder.Ignore(u => u.LimiteEmprestimos);
        builder.Ignore(u => u.PrazoDevolucaoDias);

        builder.HasIndex(u => u.Email).IsUnique();

        builder.HasDiscriminator<string>("Tipo")
            .HasValue<Aluno>("Aluno")
            .HasValue<Professor>("Professor");

        builder.Property("Tipo").HasMaxLength(20);
    }
}

public class AlunoConfiguration : IEntityTypeConfiguration<Aluno>
{
    public void Configure(EntityTypeBuilder<Aluno> builder)
    {
        builder.Property(a => a.Rm).HasMaxLength(10);
    }
}

public class ProfessorConfiguration : IEntityTypeConfiguration<Professor>
{
    public void Configure(EntityTypeBuilder<Professor> builder)
    {
        builder.Property(p => p.Departamento).HasMaxLength(100);
    }
}
