namespace Ticketing.Application.UserModel
{
	public class UserProfileResponseByAdmin
	{
		public string Id { get; set; }

		public string UserName { get; set; }

		public string Email { get; set; }

		public string FirstName { get; set; }

		public string LastName { get; set; }

		public string CountryCode { get; set; }

		public string PhoneNumber { get; set; }

		public string ProfilePictureUrl { get; set; }

		public string Role { get; set; }

		public string EmployeeId { get; set; }

		public DateTime DateOfBirth { get; set; }

		public bool LockoutEnd { get; set; }

		public string LockoutEndDate { get; set; }


	}
}
