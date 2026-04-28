using Geo.DAL.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Geo.DAL;

public sealed class GeoDbContextFactory : IDesignTimeDbContextFactory<GeoDbContext>
{
    public GeoDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<GeoDbContext>();
        options.UseNpgsql(
            "Host=localhost;Port=5433;Database=agroscout_posts;Username=postgres;Password=Rasher",
            x =>
            {
                x.MigrationsHistoryTable("__EFMigrationsHistory", "geo");
                x.UseNetTopologySuite();
            });
        return new GeoDbContext(options.Options);
    }
}
