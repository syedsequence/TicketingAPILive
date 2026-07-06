using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using Ticketing.Application.AuthModel;
using Ticketing.Application.Constants;
using Ticketing.Application.Exceptions;
using Ticketing.Application.Services.Interfaces;

namespace Ticketing.Application.Services
{
	public class AuthService : IAuthService
	{
		private readonly UserManager<TicketingUser> _userManager;
		private readonly SignInManager<TicketingUser> _signInManager;
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly IImageService _imageService;
		private readonly ITokenService _tokenService;
		protected IConfiguration _config;

		public AuthService(UserManager<TicketingUser> userManager, SignInManager<TicketingUser> signInManager, RoleManager<IdentityRole> roleManager, IConfiguration config, IImageService imageService, ITokenService tokenService)
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_roleManager = roleManager;
			_config = config;
			_imageService = imageService;
			_tokenService = tokenService;
		}

		public async Task<RegisterResponse> Register(RegisterRequest register)
		{
			try
			{
				var user = await _userManager.FindByEmailAsync(register.Email);

				if(user != null)
					throw new BadCustomException(AuthMessages.EmailAlreadyExists);

				if(!await _roleManager.RoleExistsAsync(register.Role))
					throw new BadCustomException(AuthMessages.RoleNotFound);

				var ticketUser = new TicketingUser
				{
					FirstName = register.FirstName,
					LastName = register.LastName,
					Email = register.Email,
					UserName = register.Email
				};

				if(register.ProfileImage != null)
				{
					ticketUser.ProfilePictureUrl =
						await _imageService.UploadImageAsync(
							register.ProfileImage,
							"ProfileImages");
				}

				var result = await _userManager.CreateAsync(
					ticketUser,
					register.Password);

				if(!result.Succeeded)
					throw new BadCustomException(AuthMessages.UserRegistrationFailed);

				await _userManager.AddToRoleAsync(ticketUser, register.Role);

				return new RegisterResponse
				{
					UserId = ticketUser.Id,
					FirstName = ticketUser.FirstName,
					LastName = ticketUser.LastName,
					Email = ticketUser.Email,
					ProfilePictureUrl = ticketUser.ProfilePictureUrl ?? string.Empty,
					Role = register.Role
				};
			}
			catch(BadCustomException)
			{
				throw;
			}
			catch(Exception ex)
			{
				throw new BadCustomException(ex.Message);
			}
		}

		public async Task<LoginResponse> Login(LoginRequest login)
		{
			try
			{
				var user = await _userManager.FindByEmailAsync(login.Email);

				if(user == null)
					throw new BadCustomException(AuthMessages.UserNotFound);

				var result = await _signInManager.CheckPasswordSignInAsync(
					user,
					login.Password,
					false);

				if(!result.Succeeded)
					throw new BadCustomException(AuthMessages.InvalidPassword);

				var token = await _tokenService.GenerateAccessTokenAsync(user);
				var refreshToken = _tokenService.GenerateRefreshToken();

				user.RefreshToken = refreshToken;
				user.LastLoginTime = DateTime.UtcNow;
				user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(
					Convert.ToDouble(_config["Jwt:RefreshTokenDurationInDays"]));

				var updateResult = await _userManager.UpdateAsync(user);

				if(!updateResult.Succeeded)
					throw new BadCustomException(AuthMessages.UserLoginFailed);

				var roles = await _userManager.GetRolesAsync(user);

				return new LoginResponse
				{
					UserId = user.Id,
					LastLoggedIn = user.LastLoginTime,
					Token = token,
					RefreshToken = refreshToken,
					RefreshTokenExpiryTime = user.RefreshTokenExpiryTime,
					Role = roles.FirstOrDefault()
				};
			}
			catch(BadCustomException)
			{
				throw;
			}
			catch(Exception ex)
			{
				throw new BadCustomException(ex.Message);
			}
		}

		public async Task<RefreshTokenResponse> RefreshToken(RefreshTokenRequest request)
		{
			try
			{
				var user = await _userManager.FindByIdAsync(request.UserId);

				if(user == null)
					throw new BadCustomException(AuthMessages.UserNotFound);

				var principal = _tokenService.GetPrincipalFromExpiredToken(request.Token);

				var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

				if(string.IsNullOrWhiteSpace(userId) || userId != user.Id)
					throw new BadCustomException(AuthMessages.InvalidToken);

				if(user.RefreshToken != request.RefreshToken)
					throw new BadCustomException(AuthMessages.InvalidRefreshToken);

				if(user.RefreshTokenExpiryTime <= DateTime.UtcNow)
					throw new BadCustomException(AuthMessages.RefreshTokenExpired);

				var newToken = await _tokenService.GenerateAccessTokenAsync(user);
				var newRefreshToken = _tokenService.GenerateRefreshToken();

				user.RefreshToken = newRefreshToken;
				user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(
					Convert.ToDouble(_config["Jwt:RefreshTokenDurationInDays"]));

				var updateResult = await _userManager.UpdateAsync(user);

				if(!updateResult.Succeeded)
					throw new BadCustomException(AuthMessages.TokenGenerationFailed);

				return new RefreshTokenResponse
				{
					UserId = user.Id,
					Token = newToken,
					RefreshToken = newRefreshToken,
					RefreshTokenExpiration = user.RefreshTokenExpiryTime
				};
			}
			catch(BadCustomException)
			{
				throw;
			}
			catch(Exception ex)
			{
				throw new BadCustomException(ex.Message);
			}
		}

		public async Task<bool> ChangePassword(ChangePasswordRequest request)
		{
			try
			{
				if(request.NewPassword != request.ConfirmPassword)
					throw new BadCustomException(AuthMessages.PasswordDoesNotMatch);

				var user = await _userManager.FindByIdAsync(request.UserId);

				if(user == null)
					throw new BadCustomException(AuthMessages.UserNotFound);

				var result = await _userManager.ChangePasswordAsync(
					user,
					request.CurrentPassword,
					request.NewPassword);

				if(!result.Succeeded)
				{
					throw new BadCustomException(
						string.Join(", ", result.Errors.Select(e => e.Description)));
				}

				return true;
			}
			catch(BadCustomException)
			{
				throw;
			}
			catch(Exception ex)
			{
				throw new BadCustomException(ex.Message);
			}
		}

		public async Task<bool> ResetPassword(ResetPasswordRequest request)
		{
			try
			{
				if(request.NewPassword != request.ConfirmPassword)
					throw new BadCustomException(AuthMessages.PasswordDoesNotMatch);

				var user = await _userManager.FindByIdAsync(request.UserId);

				if(user == null)
					throw new BadCustomException(AuthMessages.UserNotFound);

				var token = await _userManager.GeneratePasswordResetTokenAsync(user);

				var result = await _userManager.ResetPasswordAsync(
					user,
					token,
					request.NewPassword);

				if(!result.Succeeded)
				{
					throw new BadCustomException(
						string.Join(", ", result.Errors.Select(e => e.Description)));
				}

				return true;
			}
			catch(BadCustomException)
			{
				throw;
			}
			catch(Exception ex)
			{
				throw new BadCustomException(ex.Message);
			}
		}

		public async Task<bool> Logout(string userId)
		{
			try
			{
				var user = await _userManager.FindByIdAsync(userId);

				if(user == null)
					throw new BadCustomException(AuthMessages.UserNotFound);

				if(string.IsNullOrWhiteSpace(user.RefreshToken))
					throw new BadCustomException(AuthMessages.UserAlreadyLoggedOut);

				user.RefreshToken = null;
				user.RefreshTokenExpiryTime = DateTime.UtcNow;

				var result = await _userManager.UpdateAsync(user);

				if(!result.Succeeded)
				{
					throw new BadCustomException(
						string.Join(", ", result.Errors.Select(e => e.Description)));
				}

				return true;
			}
			catch(BadCustomException)
			{
				throw;
			}
			catch(Exception ex)
			{
				throw new BadCustomException(ex.Message);
			}
		}
	}
}
