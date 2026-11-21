namespace FeidSimulator.Api.Models;

public sealed record FeidAccountResponse(
    string FeidId,
    string Email,
    string FullName,
    string AccountType,
    string InstitutionId,
    string Status);
