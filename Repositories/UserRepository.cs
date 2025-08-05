using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Responses;
using StackExchange.Redis;
using System.Linq.Expressions;

namespace PaymentGatewayPortal.Repositories
{
	public interface IUserRepository
	{
		Task<(IEnumerable<UserResponse> Items, int TotalItems)> GetAllUsersAsync(Expression<Func<AppUser, bool>>? filter = null, int page = 1, int pageSize = 10);
		Task<IEnumerable<AppUser>> GetAllUsersAsync();
		Task<bool> CheckPasswordAsync(AppUser user, string password);
		Task<AppUser> GetUserByIdAsync(string userId);
		Task<IdentityResult> CreateUserAsync(AppUser user, string password);
		Task<IdentityResult> UpdateUserAsync(AppUser user);
		Task<IdentityResult> DeleteUserAsync(string userId);
		Task<AppUser> GetUserByEmailAsync(string email);
		Task<IdentityResult> AddToRoleAsync(AppUser user, string role);
		Task<IList<string>> GetRolesAsync(AppUser user);
		Task<int> GetUsersInRoleAsync(string role);
	}
	public class UserRepository(UserManager<AppUser> userManager) : IUserRepository
	{
		private readonly UserManager<AppUser> _userManager = userManager;

		public async Task<IEnumerable<AppUser>> GetAllUsersAsync()
		{
			return await _userManager.Users.ToListAsync();
		}

		public async Task<AppUser> GetUserByIdAsync(string userId)
		{
			return await _userManager.FindByIdAsync(userId);
		}

		public async Task<AppUser> GetUserByEmailAsync(string email)
		{
			return await _userManager.FindByEmailAsync(email);
		}

		public async Task<IdentityResult> CreateUserAsync(AppUser user, string password)
		{
			return await _userManager.CreateAsync(user, password);
		}

		public async Task<IdentityResult> UpdateUserAsync(AppUser user)
		{
			return await _userManager.UpdateAsync(user);
		}

		public async Task<bool> CheckPasswordAsync(AppUser user, string password)
		{
			return await _userManager.CheckPasswordAsync(user, password);
		}

		public async Task<IdentityResult> AddToRoleAsync(AppUser user, string role)
		{
			return await _userManager.AddToRoleAsync(user, role);
		}

		public async Task<int> GetUsersInRoleAsync(string role)
		{
			return (await _userManager.GetUsersInRoleAsync(role)).Count;
		}

		public async Task<IdentityResult> DeleteUserAsync(string userId)
		{
			var user = await GetUserByIdAsync(userId);
			if (user != null)
			{
				return await _userManager.DeleteAsync(user);
			}
			return IdentityResult.Failed();
		}

		public async Task<IList<string>> GetRolesAsync(AppUser user)
		{
			return await _userManager.GetRolesAsync(user);
		}

		public async Task<(IEnumerable<UserResponse> Items, int TotalItems)> GetAllUsersAsync(Expression<Func<AppUser, bool>>? filter = null, int page = 1, int pageSize = 10)
		{
			IQueryable<AppUser> query = _userManager.Users;

			if (filter != null)
			{
				query = query.Where(filter);
			}

			var totalItems = await query.CountAsync();

			var users = await query
								.OrderByDescending(e => e.Id)
								.Skip((page - 1) * pageSize)
								.Take(pageSize)
								.ToListAsync();
			var userResponses = new List<UserResponse>();

			foreach (var user in users)
			{
				var roles = await _userManager.GetRolesAsync(user);
				userResponses.Add(new UserResponse
				{
					Id = user.Id,
					Username = user.UserName,
					Email = user.Email,
					FullName = user.FullName,
					MerchantId = user.MerchantId.ToString(),
					PhoneNumber = user.PhoneNumber,
					Roles = roles.ToArray()
				});
			}

			return (userResponses, totalItems);
		}
	}
}
