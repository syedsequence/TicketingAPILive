using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;
using Ticketing.Application.AuthModel;
using Ticketing.Application.Constants;
using Ticketing.Application.Exceptions;
using Ticketing.Application.Response;
using Ticketing.Application.Services.Interfaces;

namespace Ticketing.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : BaseController
	{
		private readonly IAuthService _authService;

		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}

		[Authorize(Roles = "SUPERADMIN")]
		[HttpPost("Register")]
		public async Task<ActionResult<APIResponse>> Register([FromForm] RegisterRequest request)
		{
			try
			{
				if(!ModelState.IsValid)
				{
					var errors = ModelState.Values
						.SelectMany(x => x.Errors)
						.Select(x => x.ErrorMessage);

					return Fail("Validation Failed", HttpStatusCode.BadRequest);
				}

				var result = await _authService.Register(request);

				return Success(result, AuthMessages.UserRegisteredSuccessfully, HttpStatusCode.Created);
			}
			catch(BadCustomException ex)
			{
				return Fail(ex.Message, HttpStatusCode.BadRequest);
			}
			catch(Exception ex)
			{
				return Error(ex);
			}
		}


		[HttpPost("Login")]
		public async Task<ActionResult<APIResponse>> Login([FromForm] LoginRequest request)
		{
			try
			{
				var result = await _authService.Login(request);

				return Success(result, AuthMessages.UserLoggedInSuccessfully);
			}
			catch(BadCustomException ex)
			{
				return Fail(ex.Message, HttpStatusCode.BadRequest);
			}
			catch(Exception ex)
			{
				return Error(ex);
			}
		}


		[HttpPost("RefreshToken")]
		public async Task<ActionResult<APIResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
		{
			try
			{
				var result = await _authService.RefreshToken(request);

				return Success(result, AuthMessages.TokenGeneratedSuccessfully);
			}
			catch(BadCustomException ex)
			{
				return Fail(ex.Message, HttpStatusCode.BadRequest);
			}
			catch(Exception ex)
			{
				return Error(ex);
			}
		}


		[Authorize]
		[HttpPost("ChangePassword")]
		public async Task<ActionResult<APIResponse>> ChangePassword([FromBody] ChangePasswordRequest request)
		{
			try
			{
				var result = await _authService.ChangePassword(request);

				return Success(result, AuthMessages.PasswordChangedSuccessfully);
			}
			catch(BadCustomException ex)
			{
				return Fail(ex.Message);
			}
			catch(Exception ex)
			{
				return Error(ex);
			}
		}


		[Authorize(Roles = "SUPERADMIN")]
		[HttpPost("ResetPassword")]
		public async Task<ActionResult<APIResponse>> ResetPassword([FromBody] ResetPasswordRequest request)
		{
			try
			{
				var result = await _authService.ResetPassword(request);

				return Success(result, AuthMessages.PasswordResetSuccessfully);
			}
			catch(BadCustomException ex)
			{
				return Fail(ex.Message);
			}
			catch(Exception ex)
			{
				return Error(ex);
			}
		}


		[Authorize]
		[HttpPost("Logout")]
		public async Task<ActionResult<APIResponse>> Logout()
		{
			try
			{
				var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

				var result = await _authService.Logout(userId);

				return Success(result, AuthMessages.UserLoggedOutSuccessfully);
			}
			catch(BadCustomException ex)
			{
				return Fail(ex.Message);
			}
			catch(Exception ex)
			{
				return Error(ex);
			}
		}
	}
}