using CyberPortal.Automation.Models;
using Microsoft.EntityFrameworkCore;

namespace CyberPortal.Automation.Data;

public class AutomationDbContext : DbContext
{
    public AutomationDbContext(DbContextOptions<AutomationDbContext> options) : base(options)
    {
    }

    public DbSet<ArticleRecord> Articles => Set<ArticleRecord>();

    public DbSet<CveRecord> Cves => Set<CveRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ArticleRecord>(entity =>
        {
            entity.ToTable("Articles");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Url).HasMaxLength(2048);
            entity.Property(x => x.ThumbnailUrl).HasMaxLength(2048);
            entity.HasIndex(x => x.Url).IsUnique();
            entity.HasIndex(x => x.GuidValue).IsUnique();
        });

        modelBuilder.Entity<CveRecord>(entity =>
        {
            entity.ToTable("Cves");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CveId).HasMaxLength(32);
            entity.Property(x => x.CveProgram).HasMaxLength(256);
            entity.HasIndex(x => x.CveId).IsUnique();
        });
    }
}
