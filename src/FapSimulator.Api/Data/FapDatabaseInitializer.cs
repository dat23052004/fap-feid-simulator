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

        foreach (var staff in FapStaffSeedData.Staff)
        {
            var feidId = $"FEID-STAFF-{staff.StaffCode}";
            if (!peopleByFeidId.TryGetValue(feidId, out var person))
            {
                person = new FapPersonEntity { FeidId = feidId };
                db.People.Add(person);
                peopleByFeidId.Add(feidId, person);
            }

            person.Email = staff.Email;
            person.FullName = staff.FullName;
            person.PersonType = "Staff";
            person.RollNumber = null;
            person.StaffCode = staff.StaffCode;
            person.Campus = staff.Campus;
            person.Status = staff.Status;
            person.Major = null;
            person.Department = staff.Department;
            person.Position = staff.Position;
            person.CurrentSemester = null;
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
