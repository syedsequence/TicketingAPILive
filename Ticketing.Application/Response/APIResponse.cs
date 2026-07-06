using System.Net;
using Ticketing.Application.Constants;

namespace Ticketing.Application.Response
{
	public class APIResponse
	{
		public bool IsSuccess { get; set; } = false;

		public HttpStatusCode StatusCode { get; set; }

		public string Message { get; set; } = string.Empty;

		public object? Data { get; set; }

		public List<string> Errors { get; set; } = new();

		public List<string> Warnings { get; set; } = new();

		public string? TraceId { get; set; }

		public DateTime Timestamp { get; set; } = DateTime.UtcNow;

		public void AddError(string error)
		{
			if(!string.IsNullOrWhiteSpace(error))
				Errors.Add(error);
		}

		public void AddErrors(IEnumerable<string> errors)
		{
			Errors.AddRange(errors);
		}

		public void AddWarning(string warning)
		{
			if(!string.IsNullOrWhiteSpace(warning))
				Warnings.Add(warning);
		}

		public void AddWarnings(IEnumerable<string> warnings)
		{
			Warnings.AddRange(warnings);
		}


		public static APIResponse Success(object? data, string message,
			HttpStatusCode statusCode = HttpStatusCode.OK)
		{
			return new APIResponse
			{
				IsSuccess = true,
				Data = data,
				Message = message,
				StatusCode = statusCode
			};
		}

		public static APIResponse Fail(string message,
			HttpStatusCode statusCode = HttpStatusCode.BadRequest)
		{
			return new APIResponse
			{
				IsSuccess = false,
				Message = message,
				StatusCode = statusCode
			};
		}

		public static APIResponse Error(Exception ex)
		{
			return new APIResponse
			{
				IsSuccess = false,
				StatusCode = HttpStatusCode.InternalServerError,
				Message = ApiMessages.InternalServerError,
				Errors = new List<string> { ex.Message }
			};
		}
	}
}