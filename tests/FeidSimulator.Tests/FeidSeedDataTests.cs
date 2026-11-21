using FeidSimulator.Api.Data;

namespace FeidSimulator.Tests;

public sealed class FeidSeedDataTests
{
    [Fact]
    public void Accounts_ContainAllLinkedTestIdentities()
    {
        var expected = new Dictionary<string, (string AccountType, string InstitutionId)>
        {
            ["datdthe181500@fpt.edu.vn"] = ("Staff", "CB0001"),
            ["quynvhe182531@fpt.edu.vn"] = ("Staff", "CB0002"),
            ["longnhhe181326@fpt.edu.vn"] = ("Staff", "CB0003"),
            ["tunglddhe181851@fpt.edu.vn"] = ("Student", "HE181851"),
        };

        foreach (var item in expected)
        {
            var account = Assert.Single(
                FeidSeedData.Accounts,
                candidate => candidate.GoogleEmail == item.Key);
            Assert.Equal(item.Value.AccountType, account.AccountType);
            Assert.Equal(item.Value.InstitutionId, account.InstitutionId);
        }
    }
}
