using Biblioteca.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Biblioteca.Api.Infrastructure.Data.Configurations;

public class LivroConfiguration : IEntityTypeConfiguration<Livro>
{
    public void Configure(EntityTypeBuilder<Livro> builder)
    {
        builder.ToTable("Livros");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Titulo).IsRequired().HasMaxLength(200);
        builder.Property(l => l.Autor).IsRequired().HasMaxLength(120);
        builder.Property(l => l.Isbn).IsRequired().HasMaxLength(13);
        builder.Property(l => l.AnoPublicacao);
        builder.Property(l => l.ExemplaresTotal);
        builder.Property(l => l.ExemplaresDisponiveis);

        builder.Ignore(l => l.Disponivel);

        builder.HasIndex(l => l.Isbn).IsUnique();
        builder.HasIndex(l => l.Autor);
    }
}
