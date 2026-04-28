using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Post.DAL.Entity;

namespace Post.DAL.Configurations;

public class PostExpertConfirmationConfiguration : IEntityTypeConfiguration<PostExpertConfirmation>
{
    public void Configure(EntityTypeBuilder<PostExpertConfirmation> builder)
    {
        builder.ToTable("PostExpertConfirmations");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.HasIndex(x => new { x.PostId, x.ExpertUserId }).IsUnique();

        builder.HasOne(x => x.Post)
            .WithMany(p => p.ExpertConfirmations)
            .HasForeignKey(x => x.PostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
