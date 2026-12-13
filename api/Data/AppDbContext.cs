using api.Entities;
using Microsoft.EntityFrameworkCore;

namespace api.Data;

/// <summary>
/// The EF Core database context for the app. Exposes the Lines, Stations,
/// LineStations, Platforms and Facilities tables, and configures keys,
/// unique indexes, maximum lengths and string storage for enums.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Line> Lines => Set<Line>();
    public DbSet<Station> Stations => Set<Station>();
    public DbSet<LineStation> LineStations => Set<LineStation>();
    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<Observation> Observations => Set<Observation>();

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

        modelBuilder.Entity<Platform>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(60).IsRequired();
            e.Property(x => x.Direction).HasMaxLength(100);

            e.HasOne(x => x.Station)
                .WithMany(s => s.Platforms)
                .HasForeignKey(x => x.StationId);
        });

        modelBuilder.Entity<Facility>(e =>
        {
            e.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.FromLevel).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.ToLevel).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.LocationText).HasMaxLength(200);
            e.HasIndex(x => new { x.StationId, x.Type });

            e.HasOne(x => x.Station)
                .WithMany(s => s.Facilities)
                .HasForeignKey(x => x.StationId);

            e.HasOne(x => x.Platform)
                .WithMany(p => p.Facilities)
                .HasForeignKey(x => x.PlatformId)
                .OnDelete(DeleteBehavior.SetNull);
        });


        modelBuilder.Entity<Observation>(e =>
        {
            e.Property(x => x.Source).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Note).HasMaxLength(300);
            e.Property(x => x.EvidenceUrl).HasMaxLength(500);

            e.HasIndex(x => new { x.FacilityId, x.CheckedAtUtc });
            e.HasIndex(x => new { x.PlatformId, x.CheckedAtUtc });

            e.HasOne(x => x.Facility)
                .WithMany(f => f.Observations)
                .HasForeignKey(x => x.FacilityId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Platform)
                .WithMany(p => p.Observations)
                .HasForeignKey(x => x.PlatformId)
                .OnDelete(DeleteBehavior.Cascade);

            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_observation_one_target",
                    "(\"FacilityId\" IS NOT NULL AND \"PlatformId\" IS NULL) " +
                    "OR (\"FacilityId\" IS NULL AND \"PlatformId\" IS NOT NULL)");

                //Sources that can be Verified.
                t.HasCheckConstraint("ck_observation_verified_source",
                    "\"Status\" <> 'Verified' " +
                    "OR \"Source\" IN ('OfficialPage','SiteVisit')");
            });
        });


    }
}