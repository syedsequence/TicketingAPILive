using System.ComponentModel.DataAnnotations;

namespace Ticketing.Application.UserModel
{
	public class UpdateUserRequestByAdmin
	{
		[Required]
		public string UserId { get; set; }

		public string EmployeeId { get; set; }

		public string FirstName { get; set; }

		public string LastName { get; set; }

		public string Email { get; set; }

		public string Role { get; set; }

		public DateTime DateOfBirth { get; set; }

		public int CountryCode { get; set; }

		public int PhoneNumber { get; set; }

		public string ProfilePictureUrl { get; set; }

		public bool LockoutEnd { get; set; } = false;
	}
}
