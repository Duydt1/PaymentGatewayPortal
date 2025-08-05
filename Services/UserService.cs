using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using System.Linq.Expressions;
using System.Net.WebSockets;

namespace PaymentGatewayPortal.Services
{
	public interface IUserService
	{
		Task<BaseApiResponse<IEnumerable<UserResponse>>> GetAllUsersAsync(Expression<Func<AppUser, bool>>? filter = null,
			int page = 1,
			int pageSize = 10);
		Task<BaseApiResponse<UserResponse>> GetUserByIdAsync(string userId);
		Task<BaseApiResponse<UserResponse>> CreateUserAsync(UserRequest user);
		Task<BaseApiResponse<AppUser>> UpdateUserAsync(string id, UserRequest user);
		Task<BaseApiResponse<bool>> DeleteUserAsync(string userId);
	}
	public class UserService(IServiceProvider serviceProvider) : IUserService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		public async Task<BaseApiResponse<IEnumerable<UserResponse>>> GetAllUsersAsync(Expression<Func<AppUser, bool>>? filter = null,
			int page = 1,
			int pageSize = 10)
		{
			var result = new BaseApiResponse<IEnumerable<UserResponse>>();
			var repo = _serviceProvider.GetService<IUserRepository>();
			var lst = await repo.GetAllUsersAsync(filter, page, pageSize);
			result.TotalItems = lst.TotalItems;
			result.IsSuccess = true;
			result.Data = lst.Items;
			return result;
		}

		public async Task<BaseApiResponse<UserResponse>> GetUserByIdAsync(string userId)
		{
			var result = new BaseApiResponse<UserResponse>();
			var repo = _serviceProvider.GetService<IUserRepository>();
			var repoUser = _serviceProvider.GetService<IUserRepository>();
			var entity = await repo.GetUserByIdAsync(userId);
			if (entity == null)
			{
				result.Status = ApiStatus.NotFound.ToString();
				result.Message = $"User is not found with id: {userId}";
				return result;
			}
			result.IsSuccess = true;
			result.Data = new UserResponse
			{
				Id = entity.Id,
				FullName = entity.FullName,
				Username = entity.UserName,
				PhoneNumber = entity.PhoneNumber,
				Email = entity.Email,
				Roles = [.. (await repo.GetRolesAsync(entity))]

			};
			return result;
		}

		public async Task<BaseApiResponse<UserResponse>> CreateUserAsync(UserRequest user)
		{
			var result = new BaseApiResponse<UserResponse>();
			var repo = _serviceProvider.GetService<IUserRepository>();
			var userExist = await repo.GetUserByEmailAsync(user.Email);
			if (userExist != null)
			{
				result.Message = "User already exist";
				result.Status = ApiStatus.Error.ToString();
				return result;
			}
			var userEntity = new AppUser
			{
				UserName = user.UserName,
				Email = user.Email,
				FullName = user.FullName,
				PhoneNumber = user.PhoneNumber,
				MerchantId = user.MerchantId,
			};
			var userResult = await repo.CreateUserAsync(userEntity, user.Password);
			if (!userResult.Succeeded)
			{
				result.Message = string.Join(",", userResult.Errors.FirstOrDefault().Description);
				result.Status = ApiStatus.Error.ToString();
				return result;
			}
			if (!string.IsNullOrEmpty(user.RoleName))
			{
				await repo.AddToRoleAsync(userEntity, user.RoleName);
			}
			result.IsSuccess = true;
			result.Data = new UserResponse
			{
				Id = userEntity.Id,
				Email = user.Email,
				FullName = user.FullName,
				PhoneNumber= user.PhoneNumber,
				Username = user.UserName,
			};

			return result;
		}

		public async Task<BaseApiResponse<AppUser>> UpdateUserAsync(string id, UserRequest user)
		{
			var result = new BaseApiResponse<AppUser>();
			var repo = _serviceProvider.GetService<IUserRepository>();
			var entity = await repo.GetUserByIdAsync(id);
			if (entity == null)
			{
				result.Message = "User is not found";
				result.Status = ApiStatus.NotFound.ToString();
				return result;
			}
			entity.UserName = user.UserName;
			entity.PhoneNumber = user.PhoneNumber;
			entity.FullName = user.FullName;
			var userResult = await repo.UpdateUserAsync(entity);
			if (!userResult.Succeeded)
			{
				result.Message = string.Join(",", userResult.Errors);
				result.Status = ApiStatus.Error.ToString();
				return result;
			}
			result.IsSuccess = true;
			result.Data = entity;
			return result;
		}

		public async Task<BaseApiResponse<bool>> DeleteUserAsync(string userId)
		{
			var result = new BaseApiResponse<bool>();
			var repo = _serviceProvider.GetService<IUserRepository>();
			var entity = await repo.GetUserByIdAsync(userId);
			if (entity == null)
			{
				result.Message = "User is not found";
				result.Status = ApiStatus.NotFound.ToString();
				return result;
			}
			var userResult = await repo.DeleteUserAsync(userId);
			if (!userResult.Succeeded)
			{
				result.Message = string.Join(",", userResult.Errors);
				result.Status = ApiStatus.Error.ToString();
				return result;
			}
			result.IsSuccess = true;
			result.Data = true;
			return result;
		}
	}
}
