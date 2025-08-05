using Microsoft.AspNetCore.Identity;
using Microsoft.VisualBasic;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using StackExchange.Redis;
using System.Data;
using System.Linq.Expressions;

namespace PaymentGatewayPortal.Services
{
	public interface IRoleService
	{
		Task<BaseApiResponse<IEnumerable<IdentityRole>>> GetAllRolesAsync(Expression<Func<IdentityRole, bool>>? filter = null,
			int page = 1,
			int pageSize = 10);
		Task<BaseApiResponse<RoleResponse>> GetRoleByIdAsync(string roleId);
		Task<BaseApiResponse<RoleResponse>> GetRoleByNameAsync(string roleName);
		Task<BaseApiResponse<string>> CreateRoleAsync(RoleRequest role);
		Task<BaseApiResponse<IdentityRole>> UpdateRoleAsync(string id, RoleRequest role);
		Task<BaseApiResponse<bool>> DeleteRoleAsync(string roleId);
		Task<BaseApiResponse<bool>> AssignRoleForUserAsync(AssignRoleRequest request);
	}
	public class RoleService(IServiceProvider serviceProvider) : IRoleService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		public async Task<BaseApiResponse<IEnumerable<IdentityRole>>> GetAllRolesAsync(Expression<Func<IdentityRole, bool>>? filter = null,
			int page = 1,
			int pageSize = 10)
		{
			var result = new BaseApiResponse<IEnumerable<IdentityRole>>();
			var repo = _serviceProvider.GetService<IRoleRepository>();
			var lst = await repo.GetAllRolesAsync(filter, page, pageSize);
			result.TotalItems = lst.TotalItems;
			result.Data = lst.Items;
			return result;
		}

		public async Task<BaseApiResponse<RoleResponse>> GetRoleByIdAsync(string roleId)
		{
			var result = new BaseApiResponse<RoleResponse>();
			var repo = _serviceProvider.GetService<IRoleRepository>();
			var repoUser = _serviceProvider.GetService<IUserRepository>();
			var entity = await repo.GetRoleByIdAsync(roleId);
			if (entity == null)
			{
				result.Status = ApiStatus.NotFound.ToString();
				result.Message = $"Role is not found with id: {roleId}";
				return result;
			}
			result.IsSuccess = true;
			result.Data = new RoleResponse
			{
				Id = entity.Id,
				Name = entity.Name,
				TotalUsers = await repoUser.GetUsersInRoleAsync(entity.Name)
			};
			return result;

		}
		public async Task<BaseApiResponse<RoleResponse>> GetRoleByNameAsync(string roleName)
		{
			var result = new BaseApiResponse<RoleResponse>();
			var repo = _serviceProvider.GetService<IRoleRepository>();
			var repoUser = _serviceProvider.GetService<IUserRepository>();
			var entity = await repo.GetRoleByNameAsync(roleName);
			if (entity == null)
			{
				result.Status = ApiStatus.NotFound.ToString();
				result.Message = $"Role is not found with name: {roleName}";
				return result;
			}
			result.IsSuccess = true;
			result.Data = new RoleResponse
			{
				Id = entity.Id,
				Name = entity.Name,
			};
			return result;
		}

		public async Task<BaseApiResponse<string>> CreateRoleAsync(RoleRequest role)
		{
			var result = new BaseApiResponse<string>();
			var repo = _serviceProvider.GetService<IRoleRepository>();
			var roleExist = await repo.RoleExistsAsync(role.Name);
			if (roleExist)
			{
				result.Message = "Role already exist";
				result.Status = ApiStatus.Error.ToString();
				return result;
			}
			var roleResult = await repo.CreateRoleAsync(new IdentityRole
			{
				Name = role.Name
			});
			if (!roleResult.Succeeded)
			{
				result.Message = string.Join(",", roleResult.Errors);
				result.Status = ApiStatus.Error.ToString();
				return result;
			}
			result.IsSuccess = roleResult.Succeeded;
			return result;
		}

		public async Task<BaseApiResponse<IdentityRole>> UpdateRoleAsync(string id, RoleRequest role)
		{
			var result = new BaseApiResponse<IdentityRole>();
			var repo = _serviceProvider.GetService<IRoleRepository>();
			var entity = await repo.GetRoleByIdAsync(id);
			if (entity == null)
			{
				result.Message = "Role is not found";
				result.Status = ApiStatus.NotFound.ToString();
				return result;
			}
			entity.Name = role.Name;
			var roleResult = await repo.UpdateRoleAsync(entity);
			if (!roleResult.Succeeded)
			{
				result.Message = string.Join(",", roleResult.Errors);
				result.Status = ApiStatus.Error.ToString();
				return result;
			}
			result.Data = entity;
			result.IsSuccess = roleResult.Succeeded;
			return result;
		}
		public async Task<BaseApiResponse<bool>> AssignRoleForUserAsync(AssignRoleRequest request)
		{
			var result = new BaseApiResponse<bool>();
			var repo = _serviceProvider.GetService<IRoleRepository>();
			var repoUser = _serviceProvider.GetService<IUserRepository>();
			var user = await repoUser.GetUserByIdAsync(request.UserId);
			if (user == null)
			{
				result.Status = ApiStatus.NotFound.ToString();
				result.Message = "User Not Found";
				return result;

			}
			var assign = await repoUser.AddToRoleAsync(user, request.RoleName);
			if (!assign.Succeeded)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = string.Join(",", assign.Errors);
				return result;
			}
			result.Data = assign.Succeeded;
			result.IsSuccess = assign.Succeeded;
			return result;
		}
		public async Task<BaseApiResponse<bool>> DeleteRoleAsync(string roleId)
		{
			var result = new BaseApiResponse<bool>();
			var repo = _serviceProvider.GetService<IRoleRepository>();
			var entity = await repo.GetRoleByIdAsync(roleId);
			if (entity == null)
			{
				result.Message = "Role is not found";
				result.Status = ApiStatus.NotFound.ToString();
				return result;
			}
			var roleResult = await repo.DeleteRoleAsync(roleId);
			if (!roleResult.Succeeded)
			{
				result.Message = string.Join(",", roleResult.Errors);
				result.Status = ApiStatus.Error.ToString();
				return result;
			}
			result.Data = roleResult.Succeeded;
			result.IsSuccess = roleResult.Succeeded;
			return result;
		}
	}
}
