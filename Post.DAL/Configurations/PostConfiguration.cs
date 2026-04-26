using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PostEntity = Post.DAL.Entity.Post;

namespace Post.DAL.Configurations;

public class PostConfiguration : IEntityTypeConfiguration<PostEntity>
{
    public void Configure(EntityTypeBuilder<PostEntity> builder)
    {
        builder.ToTable("Posts");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).ValueGeneratedOnAdd();
        builder.Property(p => p.Description).HasMaxLength(2000).IsRequired();
        builder.Property(p => p.ImageUrl).HasMaxLength(2000).IsRequired();
        // Без ValueGeneratedNever EF позначає поля як згенеровані БД при INSERT →
        // оновлення поста (верифікація) може давати DbUpdateConcurrencyException (0 rows).
        builder.Property(p => p.IsVerified).HasDefaultValue(false).ValueGeneratedNever();
        builder.Property(p => p.TrustScore).HasDefaultValue(0).ValueGeneratedNever();
        builder.Property(p => p.ExpertConfirmationCount).HasDefaultValue(0).ValueGeneratedNever();
        builder.Property(p => p.Location)
            .HasColumnName("Location")
            .HasColumnType("geometry(Point,4326)")
            .IsRequired();
        builder.Property(p => p.CreatedAt).IsRequired();

        builder.HasIndex(p => p.UserId);
    }
}
