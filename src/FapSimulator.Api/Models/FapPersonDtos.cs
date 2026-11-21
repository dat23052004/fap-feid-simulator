namespace FapSimulator.Api.Models;

public sealed record FapPersonDto(
    string FeidId,
    string Email,
    string FullName,
    string PersonType,
    string? RollNumber,
    string? StaffCode,
    string Campus,
    string Status,
    string? Major,
    string? Department,
    string? Position,
    string? CurrentSemester);

public sealed record FapStaffProfileDto(
    string StaffCode,
    string FullName,
    string Email,
    string Campus,
    string Department,
    string Position,
    string Status);

