using Microsoft.AspNetCore.Mvc;
using System.Net;
using Ticketing.Application.Constants;
using Ticketing.Application.Response;

namespace Ticketing.API.Controllers
{
	public class BaseController : ControllerBase
	{
		protected APIResponse Response = new();

		protected ActionResult<APIResponse> Success(object data, string message, HttpStatusCode code = HttpStatusCode.OK)
		{
			return Ok(APIResponse.Success(data, message, code));
		}

		protected ActionResult<APIResponse> Fail(string message, HttpStatusCode code = HttpStatusCode.BadRequest)
		{
			return Ok(APIResponse.Fail(message, code));
		}

		protected ActionResult<APIResponse> Error(Exception ex)
		{
			return Ok(new APIResponse
			{
				IsSuccess = false,
				StatusCode = HttpStatusCode.InternalServerError,
				Message = ApiMessages.InternalServerError,
				Errors = new List<string> { ex.Message }
			});
		}
	}
}