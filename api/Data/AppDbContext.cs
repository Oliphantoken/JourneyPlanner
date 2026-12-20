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
    public DbSet<OutageReport> OutageReports => Set<OutageReport>();
    public DbSet<StationNote> StationNotes => Set<StationNote>();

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
            e.Property(x => x.Area).HasMaxLength(100);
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

            e.HasDiscriminator<string>("ObservationType")
                .HasValue<FacilityObservation>("Facility")
                .HasValue<PlatformObservation>("Platform");
            e.Property("ObservationType").HasMaxLength(20);

            e.ToTable(t =>
            {
                //"Facility" and "FacilityId", no PlatformId, or vice versa
                t.HasCheckConstraint("ck_observation_one_target",
                    "(\"ObservationType\" = 'Facility' AND \"FacilityId\" IS NOT NULL AND \"PlatformId\" IS NULL) " +
                    "OR (\"ObservationType\" = 'Platform' AND \"PlatformId\" IS NOT NULL AND \"FacilityId\" IS NULL)");

                // Sources that can be "Verified".
                t.HasCheckConstraint("ck_observation_verified_source", "\"Status\" <> 'Verified' " +
                    "OR \"Source\" IN ('OfficialPage','SiteVisit')");
            });
        });

        modelBuilder.Entity<FacilityObservation>(e =>
        {
            e.HasOne(x => x.Facility)
                .WithMany(f => f.Observations)
                .HasForeignKey(x => x.FacilityId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => new { x.FacilityId, x.CheckedAtUtc });
        });

        modelBuilder.Entity<PlatformObservation>(e =>
        {
            e.HasOne(x => x.Platform)
                .WithMany(p => p.Observations)
                .HasForeignKey(x => x.PlatformId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => new { x.PlatformId, x.CheckedAtUtc });
        });

        modelBuilder.Entity<OutageReport>(e =>
        {
            e.ToTable("OutageReports", t =>
            {
                t.HasCheckConstraint("ck_outage_origin", "\"Origin\" IN ('OfficialPage','SiteVisit','CommunityReport')");
                t.HasCheckConstraint("ck_outage_resolved_after_reported", "\"ResolvedAtUtc\" IS NULL OR \"ResolvedAtUtc\" >= \"ReportedAtUtc\"");
            });

            e.Property(x => x.Issue).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Origin).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Note).HasMaxLength(200);

            e.HasOne(x => x.Facility)
             .WithMany(f => f.OutageReports)
             .HasForeignKey(x => x.FacilityId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => new { x.FacilityId, x.ResolvedAtUtc });
        });

        modelBuilder.Entity<StationNote>(e =>
        {
            e.ToTable("StationNotes", t => t.HasCheckConstraint("ck_stationnote_verified_source",
                "\"Status\" <> 'Verified' OR \"Source\" IN ('OfficialPage','SiteVisit')"));
            e.Property(x => x.Kind).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Source).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Text).HasMaxLength(500);
            e.HasOne(x => x.Station).WithMany(s => s.Notes)
             .HasForeignKey(x => x.StationId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.StationId);
        });


    }
}