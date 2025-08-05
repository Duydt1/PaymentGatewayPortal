using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Services;

namespace PaymentGatewayPortal.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class UnpaidOrdersController(IServiceProvider serviceProvider, UserContext userContext) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly UserContext _userContext = userContext;

		[HttpGet]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<Order>>>> GetUnpaidOrder([FromQuery] BaseFilterRequest filter)
		{
			filter.OwnerId = _userContext.UserId;
			var merchantId = _userContext.MerchantId.ToString();
			var service = _serviceProvider.GetRequiredService<IUnpaidOrderService>();
			var result = await service.GetAllAsync(filter);

			return result;
		}

		[HttpGet("GetUnpaidUnpaidOrder")]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<Order>>>> GetUnpaidUnpaidOrder([FromQuery] BaseFilterRequest filter)
		{
			filter.OwnerId = _userContext.UserId;
			var merchantId = _userContext.MerchantId.ToString();
			var service = _serviceProvider.GetRequiredService<IUnpaidOrderService>();
			var result = await service.GetAllAsync(filter);

			return result;
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<Order>>> GetUnpaidOrder(string id)
		{
			var service = _serviceProvider.GetRequiredService<IUnpaidOrderService>();
			var result = await service.GetByIdAsync(Guid.Parse(id));
			return result;
		}


		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteUnpaidOrder(string id)
		{
			var service = _serviceProvider.GetRequiredService<IUnpaidOrderService>();
			var result = await service.DeleteAsync(Guid.Parse(id));
			return result;
		}
	}
}
