using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FeidSimulator.Api.Data;
using FeidSimulator.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

const string googleScheme = "GoogleIdentity";

var builder = WebApplication.CreateBuilder(args);
var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataDirectory);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<FeidDbContext>(options => options.UseSqlite(
    $"Data Source={Path.Combine(dataDirectory, "feid-simulator.db")}"));
builder.Services.AddScoped<FeidAccountService>();
builder.Services.AddAuthentication()
    .AddJwtBearer(googleScheme, options =>
    {
        options.Authority = "https://accounts.google.com";
        options.Audience = builder.Configuration["Feid:GoogleClientId"];
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Feid:GoogleClientId"],
            ValidateIssuer = true,
            ValidIssuers = ["https://accounts.google.com", "accounts.google.com"],
            ValidateLifetime = true,
            NameClaimType = "name",
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();
await FeidDatabaseInitializer.InitializeAsync(app.Services);

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Redirect("/feid/login"));
app.MapGet("/feid/login", () => Results.Redirect("/feid/index.html"));
app.MapGet("/feid/config", (IConfiguration configuration) => Results.Ok(new
{
    googleClientId = configuration["Feid:GoogleClientId"] ?? string.Empty,
    rlamsReturnUrl = configuration["Feid:RlamsReturnUrl"] ?? string.Empty,
}));

app.MapPost("/api/feid/auth/google", async (
    HttpContext context,
    FeidAccountService service,
    CancellationToken cancellationToken) =>
{
    var email = context.User.FindFirstValue("email");
    var subject = context.User.FindFirstValue(JwtRegisteredClaimNames.Sub);
    var emailVerified = string.Equals(
        context.User.FindFirstValue("email_verified"),
        bool.TrueString,
        StringComparison.OrdinalIgnoreCase);
    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(subject) || !emailVerified)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status401Unauthorized,
            title: "Invalid Google identity.",
            detail: "Google did not return a verified email address.");
    }

    var result = await service.AuthenticateAsync(subject, email, cancellationToken);
    return result.Outcome switch
    {
        FeidAuthenticationOutcome.Success when result.Account is not null => Results.Ok(result.Account),
        FeidAuthenticationOutcome.NotFound => Results.Problem(
            statusCode: StatusCodes.Status403Forbidden,
            title: "FEID account not found.",
            detail: "The verified Google email is not registered in the FEID Simulator database."),
        FeidAuthenticationOutcome.Inactive => Results.Problem(
            statusCode: StatusCodes.Status403Forbidden,
            title: "FEID account is inactive."),
        _ => Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "FEID identity conflict.",
            detail: "This FEID account is already linked to another Google identity."),
    };
}).RequireAuthorization(policy => policy
    .AddAuthenticationSchemes(googleScheme)
    .RequireAuthenticatedUser());

app.Run();

public partial class Program;
