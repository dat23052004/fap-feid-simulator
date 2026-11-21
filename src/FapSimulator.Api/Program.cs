using System.Text.RegularExpressions;
using FapSimulator.Api.Data;
using FapSimulator.Api.Middleware;
using FapSimulator.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataDirectory);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<FapDbContext>(options => options.UseSqlite(
    $"Data Source={Path.Combine(dataDirectory, "fap-simulator.db")}"));
builder.Services.AddScoped<StudentLookupService>();

var app = builder.Build();
await FapDatabaseInitializer.InitializeAsync(app.Services);

app.UseStaticFiles();
app.UseMiddleware<ApiKeyMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Redirect("/fap"));
app.MapGet("/fap", () => Results.Redirect("/fap/index.html"));

var students = app.MapGroup("/api/v1/students");

students.MapGet("/{rollNumber}", async (
    string rollNumber,
    StudentLookupService service,
    CancellationToken cancellationToken) =>
{
    if (!IdentifierValidator.IsRollNumber(rollNumber))
    {
        return Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Invalid roll number.");
    }

    var profile = await service.GetProfileAsync(rollNumber, cancellationToken);
    return profile is null
        ? Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Student not found.")
        : Results.Ok(profile);
})
.WithName("GetStudentProfile")
.WithSummary("Returns the student's personal FAP profile by roll number.");

students.MapGet("/{rollNumber}/academic-record", async (
    string rollNumber,
    StudentLookupService service,
    CancellationToken cancellationToken) =>
{
    if (!IdentifierValidator.IsRollNumber(rollNumber))
    {
        return Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Invalid roll number.");
    }

    var record = await service.GetAcademicRecordAsync(rollNumber, cancellationToken);
    return record is null
        ? Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Student not found.")
        : Results.Ok(record);
})
.WithName("GetStudentAcademicRecord")
.WithSummary("Returns grades, GPA, rewards and disciplines by roll number.");

app.MapGet("/api/v1/staff/{staffCode}", async (
    string staffCode,
    StudentLookupService service,
    CancellationToken cancellationToken) =>
{
    if (!IdentifierValidator.IsStaffCode(staffCode))
    {
        return Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Invalid staff code.");
    }

    var profile = await service.GetStaffProfileAsync(staffCode, cancellationToken);
    return profile is null
        ? Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Staff member not found.")
        : Results.Ok(profile);
})
.WithName("GetStaffProfile")
.WithSummary("Returns a staff FAP profile by staff code.");

app.MapGet("/api/fap/search", async (
    string query,
    StudentLookupService service,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(query) || query.Length > 254)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "A roll number, staff code or email is required.");
    }

    var person = await service.FindPersonAsync(query, cancellationToken);
    return person is null
        ? Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "FAP profile not found.")
        : Results.Ok(person);
});

app.MapGet("/api/fap/students/{rollNumber}/academic-record", async (
    string rollNumber,
    StudentLookupService service,
    CancellationToken cancellationToken) =>
{
    var record = await service.GetAcademicRecordAsync(rollNumber, cancellationToken);
    return record is null
        ? Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Student not found.")
        : Results.Ok(record);
});

app.Run();

public partial class Program;

internal static partial class IdentifierValidator
{
    [GeneratedRegex("^[A-Za-z]{2}[0-9]{6}$", RegexOptions.CultureInvariant)]
    private static partial Regex RollNumberPattern();

    [GeneratedRegex("^CB[0-9]{4}$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
    private static partial Regex StaffCodePattern();

    public static bool IsRollNumber(string value) =>
        !string.IsNullOrWhiteSpace(value) && RollNumberPattern().IsMatch(value.Trim());

    public static bool IsStaffCode(string value) =>
        !string.IsNullOrWhiteSpace(value) && StaffCodePattern().IsMatch(value.Trim());
}
