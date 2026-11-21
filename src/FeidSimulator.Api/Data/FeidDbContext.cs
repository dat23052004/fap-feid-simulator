using Microsoft.EntityFrameworkCore;

namespace FeidSimulator.Api.Data;

public sealed class FeidDbContext(DbContextOptions<FeidDbContext> options) : DbContext(options)
{
    public DbSet<FeidAccountEntity> Accounts => Set<FeidAccountEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var account = modelBuilder.Entity<FeidAccountEntity>();
        account.ToTable("feid_account");
        account.HasKey(item => item.Id);
        account.Property(item => item.FeidId).HasMaxLength(50).IsRequired();
        account.Property(item => item.GoogleEmail).HasMaxLength(254).IsRequired();
        account.Property(item => item.GoogleSubject).HasMaxLength(255);
        account.Property(item => item.FullName).HasMaxLength(150).IsRequired();
        account.Property(item => item.AccountType).HasMaxLength(20).IsRequired();
        account.Property(item => item.InstitutionId).HasMaxLength(50).IsRequired();
        account.Property(item => item.Status).HasMaxLength(20).IsRequired();
        account.HasIndex(item => item.FeidId).IsUnique();
        account.HasIndex(item => item.GoogleEmail).IsUnique();
        account.HasIndex(item => item.GoogleSubject).IsUnique();
    }
}

public sealed class FeidAccountEntity
{
    public long Id { get; set; }
    public string FeidId { get; set; } = string.Empty;
    public string GoogleEmail { get; set; } = string.Empty;
    public string? GoogleSubject { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public string InstitutionId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? LastLoginAtUtc { get; set; }
}
