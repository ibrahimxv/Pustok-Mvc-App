using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PustokMvcApp.Models;

namespace PustokMvcApp.Data.Configurations;

public class SliderConfiguration : IEntityTypeConfiguration<Slider>
{
    public void Configure(EntityTypeBuilder<Slider> builder)
    {
        builder.HasKey(slider => slider.Id);

        builder.Property(slider => slider.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(slider => slider.Description)
            .IsRequired();

        builder.Property(slider => slider.ButtonText)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(slider => slider.ButtonUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(slider => slider.ImageUrl)
            .HasMaxLength(500);

        builder.HasIndex(slider => slider.Order);
    }
}
