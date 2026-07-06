using System.ComponentModel.DataAnnotations;

namespace Ticketing.Application.AuthModel
{
	public class ResetPasswordRequest
	{
		[Required]
		public string UserId { get; set; }

		[Required]
		public string NewPassword { get; set; }

		[Required]
		[Compare(nameof(NewPassword))]
		public string ConfirmPassword { get; set; }
	}
}
