using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductService.Domain.Models;

namespace ProductService.Infrastructure.Configurations
{
    public class VinylConfiguration : IEntityTypeConfiguration<Vinyl>
    {
        public void Configure(EntityTypeBuilder<Vinyl> builder)
        {
            builder.HasOne(v => v.Stock)
                .WithOne(s => s.Vinyl)
                .HasForeignKey<Stock>(s => s.VinylId);

            builder.Property(v => v.Price)
                .HasPrecision(18, 2);

            builder.Property(v => v.Name)
                .IsRequired()
                .HasMaxLength(200);
        }
    }
}
