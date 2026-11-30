using FeidSimulator.Api.Data;

namespace FeidSimulator.Tests;

public sealed class FeidSeedDataTests
{
    [Fact]
    public void Accounts_ContainSyncedRlamsAndFirstTimeDemoIdentities()
    {
        Assert.Equal(202, FeidSeedData.Accounts.Count);
        Assert.Equal(26, FeidSeedData.Accounts.Count(account => account.AccountType == "Staff"));
        Assert.Equal(176, FeidSeedData.Accounts.Count(account => account.AccountType == "Student"));
        Assert.Equal(
            202,
            FeidSeedData.Accounts
                .Select(account => account.GoogleEmail)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count());
        Assert.Equal(
            202,
            FeidSeedData.Accounts
                .Select(account => account.InstitutionId)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count());

        var expected = new Dictionary<string, (string AccountType, string InstitutionId)>
        {
            ["long110604@gmail.com"] = ("Staff", "CB0026"),
            ["longnhhe181326@fpt.edu.vn"] = ("Student", "HE181326"),
            ["system.admin@seed3.local"] = ("Staff", "CB0001"),
            ["campus.hl@seed3.local"] = ("Staff", "CB0002"),
            ["lab01.manager@seed3.local"] = ("Staff", "CB0006"),
            ["lab01.pm01@seed3.local"] = ("Student", "HE170101"),
            ["candidate.01@seed3.local"] = ("Student", "HE190001"),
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
