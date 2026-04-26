using Microsoft.EntityFrameworkCore;
using Post.DAL.Entity;
using PostEntity = Post.DAL.Entity.Post;

namespace Post.DAL.Context;

public class PostDbContext : DbContext
{
    public PostDbContext(DbContextOptions<PostDbContext> options) : base(options) { }

    public DbSet<PostEntity> Posts => Set<PostEntity>();
    public DbSet<PostComment> PostComments => Set<PostComment>();
    public DbSet<PostExpertConfirmation> PostExpertConfirmations => Set<PostExpertConfirmation>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PostDbContext).Assembly);
    }
}
