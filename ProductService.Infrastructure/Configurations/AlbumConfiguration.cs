using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductService.Domain.Models;


namespace ProductService.Infrastructure.Configurations
{
    public class AlbumConfiguration : IEntityTypeConfiguration<Album>
    {
        public void Configure(EntityTypeBuilder<Album> builder)
        {
            builder.HasMany(a => a.Vinyls)
                .WithOne(v => v.Album)
                .HasForeignKey(v => v.AlbumId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(200);
        }
    }
}
