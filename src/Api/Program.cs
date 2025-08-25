using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Asp.Versioning;
using CurrencyConverter.Api.Endpoints;
using CurrencyConverter.Api.Middleware;
using CurrencyConverter.Api.Observability;
using CurrencyConverter.Api.Policies;
using CurrencyConverter.Api.RateLimiting;
using CurrencyConverter.Api.Versioning;
using CurrencyConverter.Application;
using CurrencyConverter.Infrastructure;
using CurrencyConverter.Infrastructure.Providers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());

static byte[] GetSigningKeyBytes(IConfiguration cfg)
{
    var keyString = cfg["Jwt:Key"] ?? throw new InvalidOperationException("Missing Jwt:Key");
    try
    {

        return Convert.FromBase64String(keyString);
    }
    catch
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(keyString);
        if (bytes.Length < 32)
            throw new InvalidOperationException("Jwt:Key must be at least 32 bytes (256 bits) for HS256.");
        return bytes;
    }
}
var signingKey = new SymmetricSecurityKey(GetSigningKeyBytes(builder.Configuration));

builder.Services.AddCors(o =>
{
    o.AddPolicy("default", p => p.AllowAnyHeader().AllowAnyMethod());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo { Title = "Currency API", Version = "v1" });
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "JWT Authorization header",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });
    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [ new OpenApiSecurityScheme{ Reference = new OpenApiReference{ Type = ReferenceType.SecurityScheme, Id = "Bearer" } } ] = []
    });
});

builder.Services
    .AddProblemDetailsEx()
    .AddApiVersioningEx()
    .AddClientRateLimiting()
    .AddOtel(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = signingKey
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("reader", p => p.RequireRole("Reader", "Admin"));
    options.AddPolicy("admin", p => p.RequireRole("Admin"));
});

builder.Services.AddHttpClient("frankfurter")
    .AddPolicyHandler(ResiliencePolicies.GetRetryPolicy())
    .AddPolicyHandler(ResiliencePolicies.GetCircuitBreakerPolicy());

builder.Services.AddScoped(sp => sp.GetRequiredService<ProviderFactory>().Resolve());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.MapGet("/v1/auth/dev-token", (string role = "Reader") =>
    {
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.Role, role),
            new Claim("client_id", "dev-client")
        };
        var token = new JwtSecurityToken(
            issuer: "dev",
            audience: "clients",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds);

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return Results.Ok(new { token = jwt });
    }).AllowAnonymous();
}

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseCors();
app.UseRateLimiter();
app.UseSerilogRequestLogging();
app.UseMiddleware<ClientContextMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

var vset = app.NewApiVersionSet().HasApiVersion(new ApiVersion(1, 0)).Build();
app.MapHealth(vset);
app.MapExchange(vset);

app.Run();
