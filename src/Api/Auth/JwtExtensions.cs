using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace CurrencyConverter.Api.Auth;

public static class JwtExtensions
{
    public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration cfg)
    {
        var issuer = cfg["Jwt:Issuer"]!; var audience = cfg["Jwt:Audience"]!; var key = cfg["Jwt:Key"];
        var keyBytes = key is not null ? System.Text.Encoding.UTF8.GetBytes(key) : null;

        services.AddAuthentication(o =>
        {
            o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(o =>
        {
            if (keyBytes is not null)
            {
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true, ValidIssuer = issuer,
                    ValidateAudience = true, ValidAudience = audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                    ValidateLifetime = true
                };
            }
            var authority = cfg["Jwt:Authority"];
            if (!string.IsNullOrEmpty(authority)) { o.Authority = authority; }
        });
        services.AddAuthorization(o =>
        {
            o.AddPolicy("reader", p => p.RequireClaim(ClaimTypes.Role, Roles.Reader, Roles.Admin));
            o.AddPolicy("admin", p => p.RequireClaim(ClaimTypes.Role, Roles.Admin));
        });
        return services;
    }
}
