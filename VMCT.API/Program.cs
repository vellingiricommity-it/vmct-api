using VMCT.Application;
using VMCT.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var corsOriginsSetting = builder.Configuration["VMCT_CORS"];
var corsOrigins = string.IsNullOrWhiteSpace(corsOriginsSetting)
    ? builder.Environment.IsEnvironment("Local")
        ? ["http://localhost:4200", "https://localhost:4200"]
        : throw new InvalidOperationException("VMCT_CORS must be configured as a comma-separated list of allowed origins.")
    : corsOriginsSetting.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

if (corsOrigins.Length == 0)
{
    throw new InvalidOperationException("VMCT_CORS must contain at least one allowed origin.");
}

// Add services to the container.

builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()));

builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "VMCT API",
        Version = "v1"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local"))
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "VMCT API v1"));
    app.MapGet("/", () => Results.Redirect("/swagger"));
}

app.UseHttpsRedirection();

app.UseCors("Frontend");
app.UseAuthorization();

app.MapControllers();

app.Run();
