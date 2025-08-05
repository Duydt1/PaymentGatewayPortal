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
	public class OrdersController(IServiceProvider serviceProvider, UserContext userContext) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly UserContext _userContext = userContext;

		[HttpGet]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<Order>>>> GetOrder([FromQuery] BaseFilterRequest filter)
		{
			filter.OwnerId = _userContext.UserId;
			var merchantId = _userContext.MerchantId.ToString();
			var service = _serviceProvider.GetRequiredService<IOrderService>();
			var result = await service.GetAllAsync(filter);

			return result;
		}

		[HttpGet("GetUnpaidOrder")]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<Order>>>> GetUnpaidOrder([FromQuery] BaseFilterRequest filter)
		{
			filter.OwnerId = _userContext.UserId;
			var merchantId = _userContext.MerchantId.ToString();
			var service = _serviceProvider.GetRequiredService<IOrderService>();
			var result = await service.GetAllUnpaidAsync(filter);

			return result;
		}


		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<Order>>> GetOrder(string id)
		{
			var service = _serviceProvider.GetRequiredService<IOrderService>();
			var result = await service.GetByIdAsync(Guid.Parse(id));
			return result;
		}

		[HttpPut("{id}")]
		public async Task<ActionResult<BaseApiResponse<Order>>> PutOrder(string id, OrderRequest request)
		{
			var result = new BaseApiResponse<Order>();
			if (id != request.Id)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Id is invalid";
				return result;
			}
			var service = _serviceProvider.GetRequiredService<IOrderService>();
			result = await service.UpdateAsync(Guid.Parse(id), request);
			return result;
		}

		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<Order>>> PostOrder(OrderRequest request)
		{
			if (_userContext.IsAdmin)
			{
				request.OwnerId = Guid.Empty;
				request.MerchantId = Guid.Empty;
			}
			request.OwnerId = _userContext.UserId;
			request.MerchantId = _userContext.MerchantId;
			var service = _serviceProvider.GetRequiredService<IOrderService>();
			request.Status = (int)OrderStatus.New;
			var result = await service.CreateAsync(request);
			return result;
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteOrder(string id)
		{
			var service = _serviceProvider.GetRequiredService<IOrderService>();
			var result = await service.DeleteAsync(Guid.Parse(id));
			return result;
		}

		[HttpGet("pdf/{id}")]
		public async Task<IActionResult> PrintInvoice(string id)
		{
			var service = _serviceProvider.GetRequiredService<IOrderService>();
			var pdfBytes = await service.PrintOrderInvoice(Guid.Parse(id));
			return File(pdfBytes.Data, "application/pdf", $"invoice_{id}.pdf");
		}

		[HttpGet("GenerateQrCode/{id}")]
		public async Task<ActionResult<BaseApiResponse<QrCodeResponse>>> GenerateQrCode(string id)
		{
			var service = _serviceProvider.GetRequiredService<IOrderService>();
			var result = await service.GenerateQrCode(Guid.Parse(id));
			return result;
		}

		[HttpGet("CheckOrder/{id}")]
		public async Task<ActionResult<BaseApiResponse<string>>> CheckOrder(string id)
		{
			var service = _serviceProvider.GetRequiredService<IOrderService>();
			var result = await service.CheckQrCode(Guid.Parse(id));
			return result;
		}

		[HttpPost("UpdateQrCodeStatus")]
		public async Task<ActionResult<BaseApiResponse<string>>> UpdateQrCodeStatus([FromBody] UpdateQrCodeStatusRequest request )
		{
			var service = _serviceProvider.GetRequiredService<IOrderService>();
			return await service.UpdateQrCodeStatus(request);
		}
	}
}
