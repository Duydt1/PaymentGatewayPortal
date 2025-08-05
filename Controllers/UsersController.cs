using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Services;
using System.Security.Claims;

namespace PaymentGatewayPortal.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class UsersController(IServiceProvider serviceProvider) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		[HttpGet]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<UserResponse>>>> GetAppUser([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
		{
			var service = _serviceProvider.GetRequiredService<IUserService>();
			var result = await service.GetAllUsersAsync(null, page, pageSize);

			return result;
		}


		[HttpGet("Detail")]
		public async Task<ActionResult<BaseApiResponse<UserResponse>>> GetAppUser()
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var service = _serviceProvider.GetRequiredService<IUserService>();
			var result = await service.GetUserByIdAsync(userId);
			return result;
		}

		[HttpPut("{id}")]
		public async Task<ActionResult<BaseApiResponse<AppUser>>> PutAppUser(string id, UserRequest request)
		{
			var result = new BaseApiResponse<AppUser>();
			var service = _serviceProvider.GetRequiredService<IUserService>();
			result = await service.UpdateUserAsync(id, request);
			return result;
		}

		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<UserResponse>>> PostAppUser(UserRequest request)
		{
			var service = _serviceProvider.GetRequiredService<IUserService>();
			var result = await service.CreateUserAsync(request);
			return result;
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteAppUser(string id)
		{
			var service = _serviceProvider.GetRequiredService<IUserService>();
			var result = await service.DeleteUserAsync(id);
			return result;
		}
		
	}
}
