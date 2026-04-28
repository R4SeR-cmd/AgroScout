using Geo.DAL.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Geo.DAL.Configurations;

public class FieldConfiguration : IEntityTypeConfiguration<Field>
{
    public void Configure(EntityTypeBuilder<Field> builder)
    {
        builder.ToTable("Fields");

        builder.HasKey(f => f.Id);
        builder.Property(f => f.Name).HasMaxLength(500).IsRequired();
        builder.Property(f => f.Area)
            .HasColumnType("geometry(Polygon,4326)")
            .IsRequired();

        builder.HasIndex(f => f.UserId);
    }
}
