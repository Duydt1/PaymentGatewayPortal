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
	public class TransactionLogsController(IServiceProvider serviceProvider, UserContext userContext) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly UserContext _userContext = userContext;

		// GET: api/TransactionLogs
		[HttpGet]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<TransactionLog>>>> GetTransactionLog([FromQuery] BaseFilterRequest filter)
		{
			filter.OwnerId = _userContext.UserId;
			var merchantId = _userContext.MerchantId.ToString();
			var service = _serviceProvider.GetRequiredService<ITransactionLogService>();
			var result = await service.GetAllAsync(filter);

			return result;
		}


		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<TransactionLog>>> GetTransactionLog(string id)
		{
			var service = _serviceProvider.GetRequiredService<ITransactionLogService>();
			var result = await service.GetByIdAsync(Guid.Parse(id));
			return result;
		}

		// PUT: api/TransactionLogs/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPut("{id}")]
		public async Task<ActionResult<BaseApiResponse<TransactionLog>>> PutTransactionLog(string id, TransactionLogRequest request)
		{
			var result = new BaseApiResponse<TransactionLog>();
			if (id != request.Id)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Id is invalid";
				return result;
			}
			var service = _serviceProvider.GetRequiredService<ITransactionLogService>();
			result = await service.UpdateAsync(Guid.Parse(id), request);
			return result;
		}

		// POST: api/TransactionLogs
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<TransactionLog>>> PostTransactionLog(TransactionLogRequest request)
		{
			request.OwnerId = _userContext.UserId;
			request.MerchantId = _userContext.MerchantId;
			var service = _serviceProvider.GetRequiredService<ITransactionLogService>();
			var result = await service.CreateAsync(request);
			return result;
		}

		// DELETE: api/TransactionLogs/5
		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteTransactionLog(string id)
		{
			var service = _serviceProvider.GetRequiredService<ITransactionLogService>();
			var result = await service.DeleteAsync(Guid.Parse(id));
			return result;
		}

	}
}
