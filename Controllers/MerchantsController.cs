using Azure.Core;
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
	public class MerchantsController(IServiceProvider serviceProvider, UserContext userContext, ILogger<SettingsController> logger) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly UserContext _userContext = userContext;
		private readonly ILogger<SettingsController> _logger = logger;

		[HttpGet]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<Merchant>>>> GetMerchant([FromQuery] BaseFilterRequest filter)
		{
			//filter.OwnerId = _userContext.UserId;
			var service = _serviceProvider.GetRequiredService<IMerchantService>();
			var result = await service.GetAllAsync(filter);

			return result;
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<Merchant>>> GetMerchant(string id)
		{
			var service = _serviceProvider.GetRequiredService<IMerchantService>();
			var result = await service.GetByIdAsync(Guid.Parse(id));
			return result;
		}

		[HttpPut("{id}")]
		public async Task<ActionResult<BaseApiResponse<Merchant>>> PutMerchant(string id, MerchantRequest merchant)
		{
			//merchant.OwnerId = _userContext.UserId;
			var result = new BaseApiResponse<Merchant>();
			if (string.IsNullOrEmpty(id))
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Id is invalid";
				return result;
			}
			var service = _serviceProvider.GetRequiredService<IMerchantService>();
			result = await service.UpdateAsync(Guid.Parse(id), merchant);
			return result;
		}


		[HttpPost("AddMerchantSecretKey")]
		public async Task<ActionResult<BaseApiResponse<Merchant>>> AddMerchantSecretKey(MerchantRequest merchant)
		{
			var service = _serviceProvider.GetRequiredService<IMerchantService>();
			var result = await service.AddSecretKeyAsync(merchant);
			return result; 
		}

		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<Merchant>>> PostMerchant(MerchantRequest merchant)
		{
			var service = _serviceProvider.GetRequiredService<IMerchantService>();
			var response = new BaseApiResponse<Merchant>();
			if(_userContext.IsAdmin)
			{
				 response = await service.CreateAsync(merchant);
			}
			else
			{
				response.Status = ApiStatus.Forbidden.ToString();
				response.Message = "Không có quyền để tạo Merchant";
				_logger.LogWarning("Không có quyền để tạo Merchant");
			}
			
			return response;
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteMerchant(string id)
		{
			var service = _serviceProvider.GetRequiredService<IMerchantService>();
			var result = await service.DeleteAsync(Guid.Parse(id));
			return result;
		}
	}
}
