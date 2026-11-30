using Microsoft.EntityFrameworkCore;

namespace FeidSimulator.Api.Data;

public static class FeidDatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<FeidDbContext>();

        await db.Database.EnsureCreatedAsync(cancellationToken);

        var seedFeidIds = FeidSeedData.Accounts
            .Select(seed => seed.FeidId)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var seedEmailOwners = FeidSeedData.Accounts
            .ToDictionary(seed => seed.GoogleEmail, seed => seed.FeidId, StringComparer.OrdinalIgnoreCase);

        var existingAccounts = await db.Accounts.ToListAsync(cancellationToken);
        var staleAccounts = existingAccounts
            .Where(account =>
                !seedFeidIds.Contains(account.FeidId) ||
                (seedEmailOwners.TryGetValue(account.GoogleEmail, out var expectedFeidId) &&
                 !string.Equals(expectedFeidId, account.FeidId, StringComparison.OrdinalIgnoreCase)))
            .ToArray();
        if (staleAccounts.Length > 0)
        {
            db.Accounts.RemoveRange(staleAccounts);
            await db.SaveChangesAsync(cancellationToken);
        }

        var accountsByFeidId = await db.Accounts.ToDictionaryAsync(
            account => account.FeidId,
            StringComparer.OrdinalIgnoreCase,
            cancellationToken);

        foreach (var seed in FeidSeedData.Accounts)
        {
            if (!accountsByFeidId.TryGetValue(seed.FeidId, out var account))
            {
                account = new FeidAccountEntity { FeidId = seed.FeidId };
                db.Accounts.Add(account);
                accountsByFeidId.Add(seed.FeidId, account);
            }
            else if (!string.Equals(account.GoogleEmail, seed.GoogleEmail, StringComparison.OrdinalIgnoreCase))
            {
                account.GoogleSubject = null;
            }

            account.GoogleEmail = seed.GoogleEmail;
            account.FullName = seed.FullName;
            account.AccountType = seed.AccountType;
            account.InstitutionId = seed.InstitutionId;
            account.Status = seed.Status;
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
