using FapSimulator.Api.Data;
using FapSimulator.Api.Services;

namespace FapSimulator.Tests;

public sealed class MockDataTests
{
    [Fact]
    [Trait("Type", "Boundary")]
    public void MockData_WhenLoaded_ContainsAllValidStudentRecordsAndTestAccounts()
    {
        Assert.Equal(151, MockStudentData.Students.Count);
        Assert.Equal(
            151,
            MockStudentData.Students
                .Select(student => student.RollNumber)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count());
        Assert.Equal(151, MockAcademicData.SemestersByRollNumber.Count);

        foreach (var student in MockStudentData.Students)
        {
            var semesters = MockAcademicData.SemestersByRollNumber[student.RollNumber];
            Assert.InRange(semesters.Count, 2, 3);
            Assert.All(semesters, semester =>
            {
                Assert.InRange(semester.Grades.Count, 3, 4);
                Assert.All(semester.Grades, grade =>
                {
                    Assert.InRange(grade.FinalScore10, 0m, 10m);
                    Assert.True(grade.Credits > 0);
                });
            });
        }

        var example = AcademicGradeCalculator.BuildRecord(
            "SE180001",
            MockAcademicData.SemestersByRollNumber["SE180001"],
            MockAchievementData.RewardsByRollNumber["SE180001"],
            []);
        Assert.Equal(3.51m, example.AcademicSummary.CurrentGpa);
        Assert.Equal(34, example.AcademicSummary.AttemptedCredits);
        Assert.Equal(34, example.AcademicSummary.EarnedCredits);

        var linkedEmails = new[]
        {
            "quynvhe182531@fpt.edu.vn",
            "datdthe181500@fpt.edu.vn",
            "longnhhe181326@fpt.edu.vn",
            "tunglddhe181851@fpt.edu.vn",
        };
        Assert.All(linkedEmails, email =>
        {
            var isStudent = MockStudentData.Students.Any(student => student.StudentEmail == email);
            var isStaff = FapStaffSeedData.Staff.Any(staff => staff.Email == email);
            Assert.True(isStudent || isStaff, $"FAP test account {email} was not found.");
        });
    }
}
