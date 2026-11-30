using System.Text.Json;
using FapSimulator.Api.Data;
using FapSimulator.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FapSimulator.Api.Services;

public sealed class StudentLookupService(FapDbContext db)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<StudentProfileDto?> GetProfileAsync(
        string rollNumber,
        CancellationToken cancellationToken)
    {
        var normalized = rollNumber.Trim().ToUpperInvariant();
        return await db.People
            .AsNoTracking()
            .Where(person => person.PersonType == "Student" && person.RollNumber == normalized)
            .Select(person => new StudentProfileDto(
                person.RollNumber!,
                person.FullName,
                person.Email,
                person.Major!,
                person.Campus,
                person.Status,
                person.CurrentSemester!))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<StudentAcademicRecordDto?> GetAcademicRecordAsync(
        string rollNumber,
        CancellationToken cancellationToken)
    {
        var normalized = rollNumber.Trim().ToUpperInvariant();
        var payload = await db.AcademicRecords
            .AsNoTracking()
            .Where(record => record.RollNumber == normalized)
            .Select(record => record.PayloadJson)
            .SingleOrDefaultAsync(cancellationToken);
        return payload is null
            ? null
            : JsonSerializer.Deserialize<StudentAcademicRecordDto>(payload, JsonOptions);
    }

    public async Task<FapStaffProfileDto?> GetStaffProfileAsync(
        string staffCode,
        CancellationToken cancellationToken)
    {
        var normalized = staffCode.Trim().ToUpperInvariant();
        return await db.People
            .AsNoTracking()
            .Where(person => person.PersonType == "Staff" && person.StaffCode == normalized)
            .Select(person => new FapStaffProfileDto(
                person.StaffCode!,
                person.FullName,
                person.Email,
                person.Campus,
                person.Department!,
                person.Position!,
                person.Status))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<FapPersonDto?> FindPersonAsync(
        string query,
        CancellationToken cancellationToken)
    {
        var normalized = query.Trim().ToUpperInvariant();
        return await db.People
            .AsNoTracking()
            .Where(person =>
                person.PersonType == "Student" &&
                (person.Email.ToUpper() == normalized ||
                 person.RollNumber == normalized))
            .Select(person => new FapPersonDto(
                person.FeidId,
                person.Email,
                person.FullName,
                person.PersonType,
                person.RollNumber,
                person.StaffCode,
                person.Campus,
                person.Status,
                person.Major,
                person.Department,
                person.Position,
                person.CurrentSemester))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
