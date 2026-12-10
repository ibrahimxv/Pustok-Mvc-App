using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PustokMvcApp.Models;

namespace PustokMvcApp.Data.Configurations;

public class BookImageConfiguration : IEntityTypeConfiguration<BookImage>
{
    public void Configure(EntityTypeBuilder<BookImage> builder)
    {
        builder.HasKey(bookImage => bookImage.Id);

        builder.Property(bookImage => bookImage.ImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasOne(bookImage => bookImage.Book)
            .WithMany(book => book.BookImages)
            .HasForeignKey(bookImage => bookImage.BookId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
