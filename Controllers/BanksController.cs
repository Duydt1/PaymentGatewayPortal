using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
	public class BanksController(IServiceProvider serviceProvider) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		[HttpGet("SyncBanks")]
		public async Task<IActionResult> GetBanks()
		{
			var service = _serviceProvider.GetService<IBankService>();
			await service.SynchronizeBankAsync();
			return Ok();
		}

		[HttpGet]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<Bank>>>> GetBank([FromQuery] BaseFilterRequest filter)
		{
			var service = _serviceProvider.GetRequiredService<IBankService>();
			var result = await service.GetAllAsync(filter);

			return result;
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<Bank>>> GetBank(string id)
		{
			var service = _serviceProvider.GetRequiredService<IBankService>();
			var result = await service.GetByIdAsync(Guid.Parse(id));
			return result;
		}

		[HttpPut("{id}")]
		public async Task<BaseApiResponse<Bank>> PutBank(string id, BankRequest bank)
		{
			var service = _serviceProvider.GetRequiredService<IBankService>();
			var result = await service.UpdateAsync(Guid.Parse(id), bank);
			return result;
		}

		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<Bank>>> PostBank(BankRequest bank)
		{
			var service = _serviceProvider.GetRequiredService<IBankService>();
			var result = await service.CreateAsync(bank);
			return result;

		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteBank(string id)
		{
			var service = _serviceProvider.GetRequiredService<IBankService>();
			var result = await service.DeleteAsync(Guid.Parse(id));
			return result;
		}
	}
}
