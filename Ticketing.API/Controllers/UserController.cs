//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Net;
//using Ticketing.Application.Constants;
//using Ticketing.Application.Exceptions;
//using Ticketing.Application.Response;
//using Ticketing.Application.Services.Interfaces;

//namespace Ticketing.API.Controllers
//{
//	[Route("api/[controller]")]
//	[ApiController]
//	public class UserController : BaseController
//	{
//		private readonly IUserService _userService;

//		public UserController(IUserService userService)
//		{
//			_userService = userService;
//		}

//		[Authorize(Roles = "SUPERADMIN")]
//		[HttpGet("ListAllUsers")]
//		public async Task<ActionResult<APIResponse>> ListAllUsers()
//		{
//			try
//			{
//				var result = await _userService.GetAllUsers();

//				return Success(
//					result,
//					CommonMessages.RecordFetchSuccessful,
//					HttpStatusCode.OK
//				);
//			}
//			catch(BadCustomException ex)
//			{
//				return Fail(ex.Message, HttpStatusCode.BadRequest);
//			}
//			catch(Exception ex)
//			{
//				return Error(ex);
//			}
//		}
//	}
//}