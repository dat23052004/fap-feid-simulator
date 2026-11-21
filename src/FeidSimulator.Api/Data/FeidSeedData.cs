namespace FeidSimulator.Api.Data;

public static class FeidSeedData
{
    public static readonly IReadOnlyList<FeidAccountSeed> Accounts = BuildAccounts();

    private static IReadOnlyList<FeidAccountSeed> BuildAccounts()
    {
        var accounts = new List<FeidAccountSeed>(154);
        for (var index = 1; index <= 150; index++)
        {
            var rollNumber = index switch
            {
                <= 50 => $"SE18{index:0000}",
                <= 100 => $"SE19{index - 50:0000}",
                _ => $"SE20{index - 100:0000}",
            };
            var email = index == 1 ? "dat2305204@gmail.com" : $"student{index:000}@example.test";
            accounts.Add(new FeidAccountSeed(
                $"FEID-STU-{rollNumber}", email, $"Demo Student {index:000}",
                "Student", rollNumber, "Active"));
        }

        accounts.AddRange(
        [
            new("FEID-STAFF-CB0001", "datdthe181500@fpt.edu.vn", "Đỗ Tiến Đạt", "Staff", "CB0001", "Active"),
            new("FEID-STAFF-CB0002", "quynvhe182531@fpt.edu.vn", "Nguyễn Văn Quý", "Staff", "CB0002", "Active"),
            new("FEID-STAFF-CB0003", "longnhhe181326@fpt.edu.vn", "Nguyễn Hoàng Long", "Staff", "CB0003", "Active"),
            new("FEID-STU-HE181851", "tunglddhe181851@fpt.edu.vn", "Lê Đỗ Đức Tùng", "Student", "HE181851", "Active"),
        ]);
        return accounts;
    }
}

public sealed record FeidAccountSeed(
    string FeidId,
    string GoogleEmail,
    string FullName,
    string AccountType,
    string InstitutionId,
    string Status);
