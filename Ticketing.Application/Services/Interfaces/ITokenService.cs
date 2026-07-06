using System.Security.Claims;
using Ticketing.Application.AuthModel;

namespace Ticketing.Application.Services.Interfaces
{
	public interface ITokenService
	{

		Task<string> GenerateAccessTokenAsync(TicketingUser user);

		public string GenerateRefreshToken();

		public ClaimsPrincipal GetPrincipalFromExpiredToken(string token);

		bool ValidateToken(string token);


	}
}
