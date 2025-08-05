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
	[Authorize]
	[ApiController]
	public class SettingsController(IServiceProvider serviceProvider, UserContext userContext, ILogger<SettingsController> logger) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly UserContext _userContext = userContext;
		private readonly ILogger<SettingsController> _logger = logger;

		// GET: api/Settings
		[HttpGet]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<Setting>>>> GetSetting([FromQuery] BaseFilterRequest filter)
		{
			var merchantId = _userContext.MerchantId.ToString();
			var service = _serviceProvider.GetRequiredService<ISettingService>();
			var result = await service.GetAllAsync(filter);
			_logger.LogInformation("Fetched all Settings for merchantId: {MerchantId}", merchantId);
			return result;
		}


		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<Setting>>> GetSetting(string id)
		{
			var service = _serviceProvider.GetRequiredService<ISettingService>();
			var result = await service.GetByIdAsync(Guid.Parse(id));

			if (!result.IsSuccess)
				_logger.LogWarning("Setting with ID {Id} not found", id);
			else
				_logger.LogInformation("Fetched Setting with ID: {Id}", id);

			return result;
		}

		[HttpPut("{id}")]
		public async Task<ActionResult<BaseApiResponse<Setting>>> PutOrder(string id, SettingRequest request)
		{
			var result = new BaseApiResponse<Setting>();
			if (id != request.Id)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Id is invalid";
				return result;
			}
			var service = _serviceProvider.GetRequiredService<ISettingService>();
			result = await service.UpdateAsync(Guid.Parse(id), request);
			return result;
		}


		// POST: api/Orders
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<Setting>>> PostSetting(SettingRequest request)
		{
			request.OwnerId = _userContext.UserId;
			if (!_userContext.IsAdmin)
			{
				return new BaseApiResponse<Setting>()
				{
					IsSuccess = false,
					Status = ApiStatus.Unauthorized.ToString(),
					Message = "Bạn không có quyền để thêm cấu hình",

				};
			}
			var service = _serviceProvider.GetRequiredService<ISettingService>();
			var result = await service.CreateAsync(request);
			return result;
		}
		
		// DELETE: api/Settings/5
		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteSetting(string id)
		{
			var service = _serviceProvider.GetRequiredService<ISettingService>();
			var result = await service.DeleteAsync(Guid.Parse(id));

			if (result.IsSuccess)
			{
				_logger.LogInformation("Deleted Setting with ID: {Id}", id);
			}
			else
			{
				_logger.LogWarning("Failed to delete Setting with ID: {Id}. Message: {Message}", id, result.Message);
			}

			return result;
		}

	}
}
