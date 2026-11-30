using FapSimulator.Api.Data;
using FapSimulator.Api.Services;

namespace FapSimulator.Tests;

public sealed class MockDataTests
{
    [Fact]
    [Trait("Type", "Boundary")]
    public void MockData_WhenLoaded_ContainsOnlyValidStudentRecordsAndDemoStudent()
    {
        Assert.Empty(FapStaffSeedData.Staff);
        Assert.Equal(176, MockStudentData.Students.Count);
        Assert.Equal(
            176,
            MockStudentData.Students
                .Select(student => student.RollNumber)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count());
        Assert.Equal(176, MockAcademicData.SemestersByRollNumber.Count);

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
            "HE181326",
            MockAcademicData.SemestersByRollNumber["HE181326"],
            MockAchievementData.RewardsByRollNumber["HE181326"],
            []);
        Assert.Equal(3.51m, example.AcademicSummary.CurrentGpa);
        Assert.Equal(34, example.AcademicSummary.AttemptedCredits);
        Assert.Equal(34, example.AcademicSummary.EarnedCredits);

        Assert.Contains(
            MockStudentData.Students,
            student => student.StudentEmail == "longnhhe181326@fpt.edu.vn" && student.RollNumber == "HE181326");
        Assert.DoesNotContain(
            MockStudentData.Students,
            student => student.StudentEmail == "long110604@gmail.com");
        Assert.DoesNotContain(
            MockStudentData.Students,
            student => student.StudentEmail == "system.admin@seed3.local");
    }
}
