//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Ticketing.Application.AuthModel;
//using Ticketing.Application.Exceptions;
//using Ticketing.Application.Services.Interfaces;
//using Ticketing.Application.UserModel;

//namespace Ticketing.Application.Services
//{
//	public class UserService : IUserService
//	{
//		private readonly UserManager<TicketingUser> _userManager;
//		private readonly RoleManager<IdentityRole> _roleManager;

//		public UserService(UserManager<TicketingUser> userManager, RoleManager<IdentityRole> roleManager)
//		{
//			_userManager = userManager;
//			_roleManager = roleManager;
//		}


//		public async Task<List<Dictionary<string, string>>> GetAllUsers()
//		{
//			try
//			{
//				var allUsers = new List<Dictionary<string, string>>();
//				var users = await _userManager.Users.ToListAsync();

//				foreach(var user in users)
//				{
//					var userRoles = await _userManager.GetRolesAsync(user);
//					var userDict = new Dictionary<string, string>
//					{
//						{ "UserId", user.Id },
//						{ "UserName", user.UserName },
//						{ "Email", user.Email },
//						{"ProfilePictureUrl",user.ProfilePictureUrl },
//						{ "Roles", string.Join(", ", userRoles) },
//						{ "LastLoginAt",user.LastLoginTime.ToString()}
//					};
//					allUsers.Add(userDict);
//				}
//				return allUsers;
//			}

//			catch(Exception ex)
//			{
//				throw new BadCustomException(ex.Message);
//			}
//		}

//		public Task<UserProfileResponse> GetUser(string _userId)
//		{
//			throw new NotImplementedException();
//		}

//		public Task<UserProfileResponseByAdmin> GetUserByAdmin(string _userId)
//		{
//			throw new NotImplementedException();
//		}

//		public Task<bool> UpdateUser(UpdateUserRequest request)
//		{
//			throw new NotImplementedException();
//		}

//		public Task<UpdateUserRequestByAdmin> UpdateUserByAdmin(string _userId)
//		{
//			throw new NotImplementedException();
//		}


//		public Task<bool> DeleteUser(string _userId)
//		{
//			throw new NotImplementedException();
//		}
//	}
//}
