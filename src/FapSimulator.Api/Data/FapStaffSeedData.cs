namespace FapSimulator.Api.Data;

public static class FapStaffSeedData
{
    // FAP Simulator stores student records only; staff identities belong exclusively to FEID.
    public static readonly IReadOnlyList<FapStaffSeed> Staff = [];
}

public sealed record FapStaffSeed(
    string StaffCode,
    string FullName,
    string Email,
    string Campus,
    string Department,
    string Position,
    string Status);
