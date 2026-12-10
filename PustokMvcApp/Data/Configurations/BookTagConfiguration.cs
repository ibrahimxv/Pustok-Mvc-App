using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PustokMvcApp.Models;

namespace PustokMvcApp.Data.Configurations;

public class BookTagConfiguration : IEntityTypeConfiguration<BookTag>
{
    public void Configure(EntityTypeBuilder<BookTag> builder)
    {
        builder.HasKey(bookTag => new { bookTag.BookId, bookTag.TagId });

        builder.HasOne(bookTag => bookTag.Book)
            .WithMany(book => book.BookTags)
            .HasForeignKey(bookTag => bookTag.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(bookTag => bookTag.Tag)
            .WithMany()
            .HasForeignKey(bookTag => bookTag.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
