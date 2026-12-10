using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PustokMvcApp.Models;

namespace PustokMvcApp.Data.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(book => book.Id);

        builder.Property(book => book.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(book => book.Description)
            .IsRequired();

        builder.Property(book => book.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(book => book.Price)
            .HasPrecision(18, 2);

        builder.HasIndex(book => book.Code)
            .IsUnique();

        builder.HasOne(book => book.Author)
            .WithMany(author => author.Books)
            .HasForeignKey(book => book.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
