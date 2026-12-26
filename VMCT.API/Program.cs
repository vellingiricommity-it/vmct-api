using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using VMCT.API.Authorization;
using VMCT.API.Identity;
using VMCT.API.Validation;
using VMCT.Application;
using VMCT.Application.Identity;
using VMCT.Infrastructure;
using VMCT.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsEnvironment("Local"))
    builder.Configuration.AddUserSecrets(typeof(Program).Assembly);

var corsOriginsSetting = builder.Configuration["VMCT_CORS"];
var corsOrigins = string.IsNullOrWhiteSpace(corsOriginsSetting)
    ? builder.Environment.IsEnvironment("Local")
        ? ["http://localhost:4200", "https://localhost:4200", "http://localhost:8100", "capacitor://localhost", "ionic://localhost"]
        : throw new InvalidOperationException("VMCT_CORS must be configured as a comma-separated list of allowed origins.")
    : corsOriginsSetting.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
if (corsOrigins.Length == 0)
    throw new InvalidOperationException("VMCT_CORS must contain at least one allowed origin.");

var jwtOptions = new JwtOptions
{
    Issuer = builder.Configuration["VMCT_JWT_ISSUER"] ?? "VMCT.API",
    Audience = builder.Configuration["VMCT_JWT_AUDIENCE"] ?? "VMCTMobile",
    SigningKey = builder.Configuration["VMCT_JWT_SIGNING_KEY"] ?? string.Empty,
    ExpiryMinutes = int.TryParse(builder.Configuration["VMCT_JWT_EXPIRY_MINUTES"], out var expiryMinutes) ? expiryMinutes : 30
};
if (Encoding.UTF8.GetByteCount(jwtOptions.SigningKey) < 32)
    throw new InvalidOperationException("VMCT_JWT_SIGNING_KEY must be configured with at least 32 random bytes outside source control.");
if (jwtOptions.ExpiryMinutes is < 5 or > 120)
    throw new InvalidOperationException("VMCT_JWT_EXPIRY_MINUTES must be between 5 and 120.");

builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.Configure<JwtOptions>(options =>
{
    options.Issuer = jwtOptions.Issuer;
    options.Audience = jwtOptions.Audience;
    options.SigningKey = jwtOptions.SigningKey;
    options.ExpiryMinutes = jwtOptions.ExpiryMinutes;
});
builder.Services.AddScoped<IAccessTokenIssuer, JwtAccessTokenIssuer>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = "name"
        };
    });
builder.Services.AddAuthorization(options =>
{
    PermissionPolicies.AddPermissionPolicies(options);
    options.AddPolicy("password-changed", policy => policy.RequireAssertion(context =>
        !bool.TryParse(context.User.FindFirst("must_change_password")?.Value, out var mustChangePassword) || !mustChangePassword));
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth-login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 8,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        }));
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
{
    Title = "VMCT API",
    Version = "v1"
}));

var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local"))
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "VMCT API v1"));
    app.MapGet("/", () => Results.Redirect("/swagger"));
}

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local"))
    app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.Run();
