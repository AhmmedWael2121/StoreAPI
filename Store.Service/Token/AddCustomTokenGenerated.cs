using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Store.Domain.Entities.Identities;
using System.IdentityModel.Tokens.Jwt;
using Store.Shared.JwtOption;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
namespace Store.Service.Token;
public static class AddCustomTokenGenerated
{
    private static readonly UserManager<AppUser> _userManager;
    private static readonly IOptions<JwtTokenOptions> _options;
    public static async Task<string> GenerateTokenAsync(AppUser user)
    {
        var AuthClaims = new List<Claim>()
        {
            new(ClaimTypes.GivenName, user.DisplayName),
            new (ClaimTypes.Email, user.Email),
            new (ClaimTypes.MobilePhone, user.PhoneNumber)
        };
        var roles = await _userManager.GetRolesAsync(user);

        foreach (var role in roles)
        {
            AuthClaims.Add(new Claim(ClaimTypes.Role, role));
        }
        var options = _options.Value;

        // Generate JWT Token : STRONGSec@$$#$@$$#$urityKey254641654@@@$$STRONGSec@$$#$@$$#$urityKey254641654@@@$$#$#$
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SecretKey));

        var token = new JwtSecurityToken(
            issuer: options.ValidIssuer,
            audience: options.ValidAudience,
            expires: DateTime.Now.AddDays(options.DurationInDays),
            claims: AuthClaims,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public static IServiceCollection AddJwtAuthBarear(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection("jwtOptions").Get<JwtTokenOptions>();
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = "Bearer";
            options.DefaultChallengeScheme = "Bearer";
        }).AddJwtBearer("Bearer", options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtOptions.ValidIssuer,
                ValidAudience = jwtOptions.ValidAudience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
            };
        });
        return services;
    }
}
