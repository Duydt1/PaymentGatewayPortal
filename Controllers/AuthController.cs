using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Services;

namespace PaymentGatewayPortal.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController(IServiceProvider serviceProvider) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		[HttpPost("Register")]
		[AllowAnonymous]
		public async Task<ActionResult<BaseApiResponse<string>>> ResgisterAsync(UserRequest request)
		{
			var service = _serviceProvider.GetService<IAuthService>();
			var result = await service.RegisterAsync(request);
			return result;
		}
		[HttpPost("Login")]
		[AllowAnonymous]
		public async Task<ActionResult<BaseApiResponse<string>>> LoginAsync(LoginRequest request)
		{
			var service = _serviceProvider.GetService<IAuthService>();
			return await service.LoginAsync(request);
		}
	}
}
