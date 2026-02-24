using CyberPortal.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CyberPortal.Api.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Cve> Cves => Set<Cve>();
    public DbSet<TechStackItem> TechStackItems => Set<TechStackItem>();
    public DbSet<AlertInboxItem> Alerts => Set<AlertInboxItem>();
    public DbSet<BookmarkItem> Bookmarks => Set<BookmarkItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TokenHash).IsRequired().HasMaxLength(200);
            entity.HasIndex(x => x.TokenHash).IsUnique();
            entity.Property(x => x.CreatedAtUtc).HasColumnType("timestamp with time zone");
            entity.Property(x => x.ExpiresAtUtc).HasColumnType("timestamp with time zone");
            entity.Property(x => x.RevokedAtUtc).HasColumnType("timestamp with time zone");

            entity.HasOne(x => x.User)
                .WithMany(x => x.RefreshTokens)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Article>(entity =>
        {
            entity.ToTable("Articles");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Url).HasMaxLength(2048);
            entity.Property(x => x.ThumbnailUrl).HasMaxLength(2048);
            entity.HasIndex(x => x.Url).IsUnique();
            entity.HasIndex(x => x.GuidValue).IsUnique();
        });

        builder.Entity<Cve>(entity =>
        {
            entity.ToTable("Cves");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CveId).HasMaxLength(32);
            entity.Property(x => x.CveProgram).HasMaxLength(256);
            entity.HasIndex(x => x.CveId).IsUnique();
        });

        builder.Entity<TechStackItem>(entity =>
        {
            entity.ToTable("TechStackItems");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(128);
            entity.Property(x => x.Vendor).HasMaxLength(128);
            entity.Property(x => x.Product).HasMaxLength(128);
            entity.Property(x => x.Version).HasMaxLength(64);
            entity.HasOne(x => x.User)
                .WithMany(x => x.TechStackItems)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<AlertInboxItem>(entity =>
        {
            entity.ToTable("AlertInboxItems");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Message).HasMaxLength(500);
            entity.Property(x => x.Severity).HasMaxLength(16);
            entity.Property(x => x.CreatedAtUtc).HasColumnType("timestamp with time zone");
            entity.HasOne(x => x.User)
                .WithMany(x => x.Alerts)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Cve)
                .WithMany(x => x.Alerts)
                .HasForeignKey(x => x.CveId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<BookmarkItem>(entity =>
        {
            entity.ToTable("BookmarkItems");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ItemType).HasMaxLength(32);
            entity.Property(x => x.CreatedAtUtc).HasColumnType("timestamp with time zone");
            entity.HasIndex(x => new { x.UserId, x.ItemType, x.ItemId }).IsUnique();
            entity.HasOne(x => x.User)
                .WithMany(x => x.Bookmarks)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
