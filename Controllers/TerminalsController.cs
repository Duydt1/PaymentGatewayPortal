using Microsoft.AspNetCore.Mvc;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Services;

namespace PaymentGatewayPortal.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class TerminalsController(IServiceProvider serviceProvider) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		// GET: api/Terminals
		//[HttpGet]
		//public async Task<ActionResult<BaseApiResponse<IEnumerable<Terminal>>>> GetTerminal([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
		//{
		//	var service = _serviceProvider.GetRequiredService<ITerminalService>();
		//	var result = await service.GetAllAsync(null, page, pageSize);

		//	return result;
		//}


		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<Terminal>>> GetTerminal(string id)
		{
			var service = _serviceProvider.GetRequiredService<ITerminalService>();
			var result = await service.GetByIdAsync(Guid.Parse(id));
			return result;
		}


		// PUT: api/Terminals/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPut("{id}")]
		public async Task<ActionResult<BaseApiResponse<Terminal>>> PutTerminal(string id, TerminalRequest merchant)
		{
			var result = new BaseApiResponse<Terminal>();
			if (id != merchant.Id)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Id is invalid";
				return result;
			}
			var service = _serviceProvider.GetRequiredService<ITerminalService>();
			result = await service.UpdateAsync(Guid.Parse(id), merchant);
			return result;
		}

		// POST: api/Terminals
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<Terminal>>> PostTerminal(TerminalRequest merchant)
		{
			var service = _serviceProvider.GetRequiredService<ITerminalService>();
			var result = await service.CreateAsync(merchant);
			return result;
		}

		// DELETE: api/Terminals/5
		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteTerminal(string id)
		{
			var service = _serviceProvider.GetRequiredService<ITerminalService>();
			var result = await service.DeleteAsync(Guid.Parse(id));
			return result;
		}
	}
}
