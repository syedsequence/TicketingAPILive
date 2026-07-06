using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Ticketing.Application.AuthModel;
using Ticketing.Application.Constants;
using Ticketing.Application.Exceptions;
using Ticketing.Application.Services.Interfaces;

namespace Ticketing.Application.Services
{
	public class TokenService : ITokenService
	{
		private readonly UserManager<TicketingUser> _userManager;
		private readonly IConfiguration _config;

		public TokenService(UserManager<TicketingUser> userManager, IConfiguration config)
		{
			_userManager = userManager;
			_config = config;

		}
		public async Task<string> GenerateAccessTokenAsync(TicketingUser user)
		{
			try
			{
				if(user == null)
					throw new BadCustomException(AuthMessages.UserNotFound);

				var secretKey = _config["MyCustomSettings:APIKEY"];

				if(string.IsNullOrWhiteSpace(secretKey))
					throw new BadCustomException(AuthMessages.TokenGenerationFailed);

				var now = DateTime.UtcNow;

				var securityKey = new SymmetricSecurityKey(
					Encoding.UTF8.GetBytes(secretKey));

				var credentials = new SigningCredentials(
					securityKey,
					SecurityAlgorithms.HmacSha256);

				var roles = await _userManager.GetRolesAsync(user);

				var claims = new List<Claim>
	{
		new(JwtRegisteredClaimNames.Sub, user.Id),
		new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
		new(JwtRegisteredClaimNames.UniqueName, user.UserName ?? string.Empty),
		new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

		new(ClaimTypes.NameIdentifier, user.Id),
		new(ClaimTypes.Name, user.UserName ?? string.Empty),
		new(ClaimTypes.Email, user.Email ?? string.Empty)
	};

				foreach(var role in roles)
				{
					claims.Add(new Claim(ClaimTypes.Role, role));
				}

				var token = new JwtSecurityToken(
					issuer: _config["Jwt:Issuer"],
					audience: _config["Jwt:Audience"],
					claims: claims,
					notBefore: now,
					expires: now.AddMinutes(
						Convert.ToDouble(_config["Jwt:DurationInMinutes"])),
					signingCredentials: credentials);

				return new JwtSecurityTokenHandler().WriteToken(token);
			}
			catch(Exception ex)
			{
				throw new BadCustomException(AuthMessages.TokenGenerationFailed);
			}
		}

		public string GenerateRefreshToken()
		{
			return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
		}

		public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
		{
			if(string.IsNullOrWhiteSpace(token))
				throw new BadCustomException(AuthMessages.InvalidToken);

			var tokenHandler = new JwtSecurityTokenHandler();

			try
			{
				var principal = tokenHandler.ValidateToken(
					token,
					new TokenValidationParameters
					{
						ValidateIssuerSigningKey = true,
						IssuerSigningKey = new SymmetricSecurityKey(
							Encoding.UTF8.GetBytes(_config["MyCustomSettings:APIKEY"]!)),

						ValidateIssuer = true,
						ValidIssuer = _config["Jwt:Issuer"],

						ValidateAudience = true,
						ValidAudience = _config["Jwt:Audience"],

						ValidateLifetime = false,

						ClockSkew = TimeSpan.Zero
					},
					out SecurityToken validatedToken);

				if(validatedToken is not JwtSecurityToken jwt ||
					!jwt.Header.Alg.Equals(
						SecurityAlgorithms.HmacSha256,
						StringComparison.OrdinalIgnoreCase))
				{
					throw new BadCustomException(AuthMessages.InvalidToken);
				}

				return principal;
			}
			catch(SecurityTokenException)
			{
				throw new BadCustomException(AuthMessages.InvalidToken);
			}
			catch(Exception)
			{
				throw new BadCustomException(AuthMessages.TokenVerificationFailed);
			}
		}

		public bool ValidateToken(string token)
		{
			if(string.IsNullOrWhiteSpace(token))
				throw new BadCustomException("Token is required.");

			var tokenHandler = new JwtSecurityTokenHandler();

			try
			{
				tokenHandler.ValidateToken(
					token,
					new TokenValidationParameters
					{
						ValidateIssuerSigningKey = true,
						IssuerSigningKey = new SymmetricSecurityKey(
							Encoding.UTF8.GetBytes(_config["MyCustomSettings:APIKEY"])),

						ValidateIssuer = true,
						ValidIssuer = _config["Jwt:Issuer"],

						ValidateAudience = true,
						ValidAudience = _config["Jwt:Audience"],

						ValidateLifetime = true,
						ClockSkew = TimeSpan.Zero
					},
					out SecurityToken validatedToken);

				if(validatedToken is not JwtSecurityToken jwt ||
					!jwt.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.OrdinalIgnoreCase))
				{
					throw new BadCustomException(AuthMessages.InvalidToken);
				}

				return true;
			}
			catch(SecurityTokenExpiredException)
			{
				throw new BadCustomException(AuthMessages.TokenExpired);
			}
			catch(SecurityTokenInvalidSignatureException)
			{
				throw new BadCustomException(AuthMessages.InvalidTokenSignature);
			}
			catch(SecurityTokenInvalidIssuerException)
			{
				throw new BadCustomException(AuthMessages.InvalidTokenIssuer);
			}
			catch(SecurityTokenInvalidAudienceException)
			{
				throw new BadCustomException(AuthMessages.InvalidTokenAudience);
			}
			catch(SecurityTokenException)
			{
				throw new BadCustomException(AuthMessages.InvalidToken);
			}
		}

	}
}
