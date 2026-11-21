using FeidSimulator.Api.Data;
using FeidSimulator.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FeidSimulator.Api.Services;

public sealed class FeidAccountService(FeidDbContext db)
{
    public async Task<FeidAuthenticationResult> AuthenticateAsync(
        string googleSubject,
        string verifiedEmail,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = verifiedEmail.Trim().ToLowerInvariant();
        var account = await db.Accounts.SingleOrDefaultAsync(
            item => item.GoogleEmail.ToLower() == normalizedEmail,
            cancellationToken);
        if (account is null)
        {
            return new FeidAuthenticationResult(FeidAuthenticationOutcome.NotFound);
        }

        if (!string.Equals(account.Status, "Active", StringComparison.OrdinalIgnoreCase))
        {
            return new FeidAuthenticationResult(FeidAuthenticationOutcome.Inactive);
        }

        if (!string.IsNullOrWhiteSpace(account.GoogleSubject) &&
            !string.Equals(account.GoogleSubject, googleSubject, StringComparison.Ordinal))
        {
            return new FeidAuthenticationResult(FeidAuthenticationOutcome.SubjectConflict);
        }

        account.GoogleSubject ??= googleSubject;
        account.LastLoginAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return new FeidAuthenticationResult(
            FeidAuthenticationOutcome.Success,
            new FeidAccountResponse(
                account.FeidId,
                account.GoogleEmail,
                account.FullName,
                account.AccountType,
                account.InstitutionId,
                account.Status));
    }
}

public enum FeidAuthenticationOutcome
{
    Success,
    NotFound,
    Inactive,
    SubjectConflict,
}

public sealed record FeidAuthenticationResult(
    FeidAuthenticationOutcome Outcome,
    FeidAccountResponse? Account = null);
