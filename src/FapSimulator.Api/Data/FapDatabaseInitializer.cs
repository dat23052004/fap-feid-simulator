using System.Text.Json;
using FapSimulator.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace FapSimulator.Api.Data;

public static class FapDatabaseInitializer
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static async Task InitializeAsync(
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<FapDbContext>();

        await db.Database.EnsureCreatedAsync(cancellationToken);
        await SeedAsync(db, cancellationToken);
    }

    private static async Task SeedAsync(FapDbContext db, CancellationToken cancellationToken)
    {
        var activeFeidIds = MockStudentData.Students
            .Select(student => $"FEID-STU-{student.RollNumber}")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var activeRolls = MockStudentData.Students
            .Select(student => student.RollNumber)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var emailOwners = MockStudentData.Students
            .ToDictionary(
                student => student.StudentEmail,
                student => $"FEID-STU-{student.RollNumber}",
                StringComparer.OrdinalIgnoreCase);

        var existingPeople = await db.People.ToListAsync(cancellationToken);
        var stalePeople = existingPeople
            .Where(person =>
                !string.Equals(person.PersonType, "Student", StringComparison.OrdinalIgnoreCase) ||
                !activeFeidIds.Contains(person.FeidId) ||
                (emailOwners.TryGetValue(person.Email, out var expectedFeidId) &&
                 !string.Equals(expectedFeidId, person.FeidId, StringComparison.OrdinalIgnoreCase)))
            .ToArray();
        var existingRecords = await db.AcademicRecords.ToListAsync(cancellationToken);
        var staleRecords = existingRecords
            .Where(record => !activeRolls.Contains(record.RollNumber))
            .ToArray();

        if (stalePeople.Length > 0 || staleRecords.Length > 0)
        {
            db.People.RemoveRange(stalePeople);
            db.AcademicRecords.RemoveRange(staleRecords);
            await db.SaveChangesAsync(cancellationToken);
        }

        var peopleByFeidId = await db.People.ToDictionaryAsync(
            person => person.FeidId,
            StringComparer.OrdinalIgnoreCase,
            cancellationToken);
        var recordsByRollNumber = await db.AcademicRecords.ToDictionaryAsync(
            record => record.RollNumber,
            StringComparer.OrdinalIgnoreCase,
            cancellationToken);

        foreach (var student in MockStudentData.Students)
        {
            var feidId = $"FEID-STU-{student.RollNumber}";
            if (!peopleByFeidId.TryGetValue(feidId, out var person))
            {
                person = new FapPersonEntity { FeidId = feidId };
                db.People.Add(person);
                peopleByFeidId.Add(feidId, person);
            }

            person.Email = student.StudentEmail;
            person.FullName = student.FullName;
            person.PersonType = "Student";
            person.RollNumber = student.RollNumber;
            person.StaffCode = null;
            person.Campus = student.Campus;
            person.Status = student.Status;
            person.Major = student.Major;
            person.Department = null;
            person.Position = null;
            person.CurrentSemester = student.CurrentSemester;

            var record = AcademicGradeCalculator.BuildRecord(
                student.RollNumber,
                MockAcademicData.SemestersByRollNumber[student.RollNumber],
                MockAchievementData.RewardsByRollNumber.GetValueOrDefault(student.RollNumber) ?? [],
                MockAchievementData.DisciplinesByRollNumber.GetValueOrDefault(student.RollNumber) ?? []);
            var payload = JsonSerializer.Serialize(record, JsonOptions);
            if (recordsByRollNumber.TryGetValue(student.RollNumber, out var academicRecord))
            {
                academicRecord.PayloadJson = payload;
            }
            else
            {
                academicRecord = new FapAcademicRecordEntity
                {
                    RollNumber = student.RollNumber,
                    PayloadJson = payload,
                };
                db.AcademicRecords.Add(academicRecord);
                recordsByRollNumber.Add(student.RollNumber, academicRecord);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
