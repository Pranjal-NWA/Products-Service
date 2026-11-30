using Microsoft.EntityFrameworkCore;
using ProductsService.Models;

namespace ProductsService.Data;

public class ProductionDbContext : DbContext
{
    public ProductionDbContext(
        DbContextOptions<ProductionDbContext> options)
        : base(options)
    {
    }

    public DbSet<ProductionStageRecord> StageRecords =>
        Set<ProductionStageRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var record = modelBuilder.Entity<ProductionStageRecord>();

        record.HasNoKey();

        // Read-only mapping. This table belongs to the dashboard database.
        record.ToView("prop_central", "nw_prod");

        record.Property(x => x.RowNo).HasColumnName("row_no");
        record.Property(x => x.PropCode).HasColumnName("prop_code");
        record.Property(x => x.Client).HasColumnName("client");

        record.Property(x => x.Thrust).HasColumnName("thrust");
        record.Property(x => x.StandardThrust).HasColumnName("standard_thrust");
        record.Property(x => x.OverallEfficiency)
            .HasColumnName("overall_efficiency");
        record.Property(x => x.StandardOverallEfficiency)
            .HasColumnName("standard_overall_efficiency");
        record.Property(x => x.MaxVibrations).HasColumnName("max_vibrations");
        record.Property(x => x.StandardMaxVibrations)
            .HasColumnName("standard_max_vibrations");

        record.Property(x => x.BladeWeight).HasColumnName("blade_weight");
        record.Property(x => x.StandardWeight).HasColumnName("standard_weight");
        record.Property(x => x.StaticBalanced).HasColumnName("static_balanced");
        record.Property(x => x.StandardBalanced)
            .HasColumnName("standard_balanced");
        record.Property(x => x.Aesthetics).HasColumnName("aesthetics");
        record.Property(x => x.StandardAesthetics)
            .HasColumnName("standard_aesthetics");
    }
}