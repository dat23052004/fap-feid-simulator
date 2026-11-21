using Microsoft.EntityFrameworkCore;

namespace FapSimulator.Api.Data;

public sealed class FapDbContext(DbContextOptions<FapDbContext> options) : DbContext(options)
{
    public DbSet<FapPersonEntity> People => Set<FapPersonEntity>();

    public DbSet<FapAcademicRecordEntity> AcademicRecords => Set<FapAcademicRecordEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var person = modelBuilder.Entity<FapPersonEntity>();
        person.ToTable("fap_person");
        person.HasKey(item => item.Id);
        person.Property(item => item.FeidId).HasMaxLength(50).IsRequired();
        person.Property(item => item.Email).HasMaxLength(254).IsRequired();
        person.Property(item => item.FullName).HasMaxLength(150).IsRequired();
        person.Property(item => item.PersonType).HasMaxLength(20).IsRequired();
        person.Property(item => item.RollNumber).HasMaxLength(50);
        person.Property(item => item.StaffCode).HasMaxLength(50);
        person.Property(item => item.Campus).HasMaxLength(100).IsRequired();
        person.Property(item => item.Status).HasMaxLength(20).IsRequired();
        person.Property(item => item.Major).HasMaxLength(150);
        person.Property(item => item.Department).HasMaxLength(150);
        person.Property(item => item.Position).HasMaxLength(150);
        person.Property(item => item.CurrentSemester).HasMaxLength(50);
        person.HasIndex(item => item.FeidId).IsUnique();
        person.HasIndex(item => item.Email).IsUnique();
        person.HasIndex(item => item.RollNumber).IsUnique();
        person.HasIndex(item => item.StaffCode).IsUnique();

        var academicRecord = modelBuilder.Entity<FapAcademicRecordEntity>();
        academicRecord.ToTable("fap_academic_record");
        academicRecord.HasKey(item => item.RollNumber);
        academicRecord.Property(item => item.RollNumber).HasMaxLength(50);
        academicRecord.Property(item => item.PayloadJson).IsRequired();
    }
}

public sealed class FapPersonEntity
{
    public long Id { get; set; }

    public string FeidId { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string PersonType { get; set; } = string.Empty;

    public string? RollNumber { get; set; }

    public string? StaffCode { get; set; }

    public string Campus { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string? Major { get; set; }

    public string? Department { get; set; }

    public string? Position { get; set; }

    public string? CurrentSemester { get; set; }
}

public sealed class FapAcademicRecordEntity
{
    public string RollNumber { get; set; } = string.Empty;

    public string PayloadJson { get; set; } = string.Empty;
}

