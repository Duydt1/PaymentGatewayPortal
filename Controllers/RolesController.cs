using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Services;

namespace PaymentGatewayPortal.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class RolesController(IServiceProvider serviceProvider) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		[HttpGet]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<IdentityRole>>>> GetIdentityRole([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
		{
			var service = _serviceProvider.GetRequiredService<IRoleService>();
			var result = await service.GetAllRolesAsync(null, page, pageSize);

			return result;
		}


		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<RoleResponse>>> GetIdentityRole(string id)
		{
			var service = _serviceProvider.GetRequiredService<IRoleService>();
			var result = await service.GetRoleByIdAsync(id);
			return result;
		}

		[HttpPut("{id}")]
		public async Task<ActionResult<BaseApiResponse<IdentityRole>>> PutIdentityRole(string id, RoleRequest request)
		{
			var result = new BaseApiResponse<IdentityRole>();
			if (id != request.Id)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Id is invalid";
				return result;
			}
			var service = _serviceProvider.GetRequiredService<IRoleService>();
			result = await service.UpdateRoleAsync(id, request);
			return result;
		}

		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<string>>> PostIdentityRole(RoleRequest request)
		{
			var service = _serviceProvider.GetRequiredService<IRoleService>();
			var result = await service.CreateRoleAsync(request);
			return result;
		}

		[HttpPost("AssignRole")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteIdentityRole(AssignRoleRequest request)
		{
			var service = _serviceProvider.GetRequiredService<IRoleService>();
			var result = await service.AssignRoleForUserAsync(request);
			return result;
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteIdentityRole(string id)
		{
			var service = _serviceProvider.GetRequiredService<IRoleService>();
			var result = await service.DeleteRoleAsync(id);
			return result;
		}

		
	}
}
