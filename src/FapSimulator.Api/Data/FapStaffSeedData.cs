namespace FapSimulator.Api.Data;

public static class FapStaffSeedData
{
    public static readonly IReadOnlyList<FapStaffSeed> Staff =
    [
        new("CB0001", "Đỗ Tiến Đạt", "datdthe181500@fpt.edu.vn", "Hoa Lac", "System Administration", "System Administrator", "Active"),
        new("CB0002", "Nguyễn Văn Quý", "quynvhe182531@fpt.edu.vn", "Hoa Lac", "Campus Administration", "Campus Administrator", "Active"),
        new("CB0003", "Nguyễn Hoàng Long", "longnhhe181326@fpt.edu.vn", "Hoa Lac", "Research Laboratory", "Lab Manager", "Active"),
    ];
}

public sealed record FapStaffSeed(
    string StaffCode,
    string FullName,
    string Email,
    string Campus,
    string Department,
    string Position,
    string Status);

