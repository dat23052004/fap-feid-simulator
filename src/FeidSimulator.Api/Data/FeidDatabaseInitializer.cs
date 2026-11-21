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

            account.GoogleEmail = seed.GoogleEmail;
            account.FullName = seed.FullName;
            account.AccountType = seed.AccountType;
            account.InstitutionId = seed.InstitutionId;
            account.Status = seed.Status;
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
