using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace PaymentGatewayPortal.Repositories
{
	public interface IRoleRepository
	{
		Task<(IEnumerable<IdentityRole> Items, int TotalItems)> GetAllRolesAsync(Expression<Func<IdentityRole, bool>>? filter = null, int page = 1, int pageSize = 10);
		Task<IdentityRole> GetRoleByIdAsync(string roleId);
		Task<IdentityResult> CreateRoleAsync(IdentityRole role);
		Task<IdentityResult> UpdateRoleAsync(IdentityRole role);
		Task<IdentityResult> DeleteRoleAsync(string roleId);
		Task<bool> RoleExistsAsync(string roleName);
		Task<IdentityRole> GetRoleByNameAsync(string roleName);
	}
	public class RoleRepository: IRoleRepository
	{
		private readonly RoleManager<IdentityRole> _roleManager;

		public RoleRepository(RoleManager<IdentityRole> roleManager)
		{
			_roleManager = roleManager;
		}
	
		public async Task<(IEnumerable<IdentityRole> Items, int TotalItems)> GetAllRolesAsync(Expression<Func<IdentityRole, bool>>? filter = null, int page = 1, int pageSize = 10)
		{
			IQueryable<IdentityRole> query = _roleManager.Roles;

			if (filter != null)
			{
				query = query.Where(filter);
			}

			var totalItems = await query.CountAsync();

			var items = await query
				.OrderByDescending(e => e.Id)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.ToListAsync();

			return (items, totalItems);
		}

		public async Task<IdentityRole> GetRoleByIdAsync(string roleId)
		{
			return await _roleManager.FindByIdAsync(roleId);
		}

		public async Task<IdentityRole> GetRoleByNameAsync(string roleName)
		{
			return await _roleManager.FindByNameAsync(roleName);
		}

		public async Task<IdentityResult> CreateRoleAsync(IdentityRole role)
		{
			return await _roleManager.CreateAsync(role);
		}

		public async Task<IdentityResult> UpdateRoleAsync(IdentityRole role)
		{
			return await _roleManager.UpdateAsync(role);
		}

		public async Task<IdentityResult> DeleteRoleAsync(string roleId)
		{
			var role = await GetRoleByIdAsync(roleId);
			if (role != null)
			{
				return await _roleManager.DeleteAsync(role);
			}
			return IdentityResult.Failed();
		}

		

		public async Task<bool> RoleExistsAsync(string roleName)
		{
			return await _roleManager.RoleExistsAsync(roleName);
		}
	}
}
