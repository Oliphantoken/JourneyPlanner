using api.Entities;
using Microsoft.EntityFrameworkCore;

namespace api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Line> Lines => Set<Line>();
    public DbSet<Station> Stations => Set<Station>();
    public DbSet<LineStation> LineStations => Set<LineStation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Line>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(60).IsRequired();
            e.Property(x => x.Colour).HasMaxLength(7).IsRequired();
        });

        modelBuilder.Entity<Station>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Code).HasMaxLength(10).IsRequired();
            e.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<LineStation>(e =>
        {
            e.HasKey(x => new { x.LineId, x.StationId });
            e.HasIndex(x => new { x.LineId, x.Sequence }).IsUnique();

            e.HasOne(x => x.Line)
                .WithMany(l => l.LineStations)
                .HasForeignKey(x => x.LineId);

            e.HasOne(x => x.Station)
                .WithMany(s => s.LineStations)
                .HasForeignKey(x => x.StationId);
        });
    }
}