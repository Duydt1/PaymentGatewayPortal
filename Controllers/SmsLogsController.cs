using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using PaymentGatewayPortal.Services;
using System.Text;

namespace PaymentGatewayPortal.Controllers
{
	[Route("api/[controller]")]
	[AllowAnonymous]
	[ApiController]
	public class SmsLogsController(IServiceProvider serviceProvider, UserContext userContext, ILogger<SmsLogsController> logger) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly UserContext _userContext = userContext;
		private readonly ILogger<SmsLogsController> _logger = logger;

		// GET: api/SmsLogs
		[HttpGet]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<SmsLog>>>> GetSmsLog([FromQuery] BaseFilterRequest filter)
		{
			filter.OwnerId = _userContext.UserId;
			var merchantId = _userContext.MerchantId.ToString();
			var service = _serviceProvider.GetRequiredService<ISmsLogService>();
			var result = await service.GetAllAsync(filter);
			_logger.LogInformation("Fetched all SmsLogs for merchantId: {MerchantId}", merchantId);
			return result;
		}


		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<SmsLog>>> GetSmsLog(string id)
		{
			var service = _serviceProvider.GetRequiredService<ISmsLogService>();
			var result = await service.GetByIdAsync(Guid.Parse(id));

			if (!result.IsSuccess)
				_logger.LogWarning("SmsLog with ID {Id} not found", id);
			else
				_logger.LogInformation("Fetched SmsLog with ID: {Id}", id);

			return result;
		}

		[HttpGet("api-key")]
		public async Task<string> GetApiKey()
		{
			return "FSbYqkMBzC8tYjcv7nxor0ZSw";
		}


		[HttpPost("SendTest")]
		public async Task<IActionResult> DebugWebhook()
		{
			Request.EnableBuffering(); 
			Request.Body.Position = 0;

			using var reader = new StreamReader(Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
			var rawBody = await reader.ReadToEndAsync();

			Request.Body.Position = 0;

			_logger.LogInformation("📦 RAW JSON: {Raw}", rawBody);

			return Ok(new { received = true });
		}


		// POST: api/SmsLogs
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<SmsLog>>> PostSmsLog([FromBody] SmsLogRequest request)
		{
			var response = new BaseApiResponse<SmsLog>();
			if (!Request.Headers.TryGetValue("X-Contacts-Key", out var apiKeyFromHeader))
			{
				response.Message = "Missing API Key";
				response.Status = ApiStatus.Unauthorized.ToString();
				return response;
			}
			var config = _serviceProvider.GetRequiredService<IConfiguration>();
			var expectedApiKey = config["ApiSetting:x-api-key"];
			if (string.IsNullOrWhiteSpace(expectedApiKey))
			{
				_logger.LogWarning("Body Message: {mess}", request.MessageBody);
				response.Status = ApiStatus.Error.ToString();
				response.Message = "Server configuration error.";
				return response;
			}

			if (apiKeyFromHeader != expectedApiKey)
			{
				response.Message = "Invalid API Key";
				response.Status = ApiStatus.Unauthorized.ToString();
				_logger.LogWarning("PostSmsLog rejected: Invalid x-api-key. Received: {Key}", apiKeyFromHeader);
				return response;
			}

			var repoSetting = _serviceProvider.GetService<ISettingService>();
			var orderPrefix = await repoSetting.GetSettingValueByKeyAsync(SettingKey.OrderIdStartKeyword.ToString());

			if (request.MessageBody.Contains(orderPrefix))
			{
				var service = _serviceProvider.GetRequiredService<ISmsLogService>();
				var result = await service.CreateAsync(request);

				if (result.IsSuccess)
					_logger.LogInformation("Created SmsLog with ID: {Id} from IP: {Ip}", result.Data?.Id, HttpContext.Connection.RemoteIpAddress);
				else
					_logger.LogWarning("Failed to create SmsLog. Reason: {Message}", result.Message);
			}

			return response;
		}
		// DELETE: api/SmsLogs/5
		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteSmsLog(string id)
		{
			var service = _serviceProvider.GetRequiredService<ISmsLogService>();
			var result = await service.DeleteAsync(Guid.Parse(id));

			if (result.IsSuccess)
			{
				_logger.LogInformation("Deleted SmsLog with ID: {Id}", id);
			}
			else
			{
				_logger.LogWarning("Failed to delete SmsLog with ID: {Id}. Message: {Message}", id, result.Message);
			}

			return result;
		}

	}
}
