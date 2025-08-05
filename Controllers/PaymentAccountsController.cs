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
	public class PaymentAccountsController(IServiceProvider serviceProvider, UserContext userContext) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly UserContext _userContext = userContext;

		[HttpGet]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<PaymentAccount>>>> GetPaymentAccount([FromQuery] BaseFilterRequest filter)
		{
			filter.OwnerId = _userContext.UserId;
			var service = _serviceProvider.GetRequiredService<IPaymentAccountService>();
			var result = await service.GetAllAsync(filter);

			return result;
		}


		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<PaymentAccount>>> GetPaymentAccount(string id)
		{
			var service = _serviceProvider.GetRequiredService<IPaymentAccountService>();
			var result = await service.GetByIdAsync(Guid.Parse(id));
			return result;
		}

		[HttpPut("{id}")]
		public async Task<ActionResult<BaseApiResponse<PaymentAccount>>> PutPaymentAccount(string id, PaymentAccountRequest request)
		{
			var result = new BaseApiResponse<PaymentAccount>();
			if (id != request.Id)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Id is invalid";
				return result;
			}
			var service = _serviceProvider.GetRequiredService<IPaymentAccountService>();
			result = await service.UpdateAsync(Guid.Parse(id), request);
			return result;
		}

		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<PaymentAccount>>> PostPaymentAccount(PaymentAccountRequest request)
		{
			request.OwnerId = _userContext.UserId;
			var service = _serviceProvider.GetRequiredService<IPaymentAccountService>();
			var result = await service.CreateAsync(request);
			return result;
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeletePaymentAccount(string id)
		{
			var service = _serviceProvider.GetRequiredService<IPaymentAccountService>();
			var result = await service.DeleteAsync(Guid.Parse(id));
			return result;
		}
	}
}
