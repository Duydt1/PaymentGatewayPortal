using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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
	public class ReceiptTemplateController(IServiceProvider serviceProvider) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		[HttpGet]
		public async Task<ActionResult<BaseApiResponse<IEnumerable<ReceiptTemplate>>>> GetReceiptTemplate([FromQuery] BaseFilterRequest filter)
		{
			var service = _serviceProvider.GetRequiredService<IReceiptTemplateService>();
			var result = await service.GetAllAsync(filter);

			return result;
		}

		[HttpGet("Template")]
		public async Task<ActionResult<BaseApiResponse<ReceiptTemplate>>> GetReceiptTemplate()
		{
			var service = _serviceProvider.GetRequiredService<IReceiptTemplateService>();
			var result = await service.GetReceiptTemplateAsync();
			return result!;
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<ReceiptTemplate>>> GetReceiptTemplate(string id)
		{
			var service = _serviceProvider.GetRequiredService<IReceiptTemplateService>();
			var result = await service.GetByIdAsync(Guid.Parse(id));
			return result;
		}

		[HttpPut("{id}")]
		public async Task<ActionResult<BaseApiResponse<ReceiptTemplate>>> PutReceiptTemplate(string id, ReceiptTemplateRequest request)
		{
			var result = new BaseApiResponse<ReceiptTemplate>();
			if (id != request.Id)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Id is invalid";
				return result;
			}
			var service = _serviceProvider.GetRequiredService<IReceiptTemplateService>();
			result = await service.UpdateAsync(Guid.Parse(id), request);
			return result;
		}

		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<ReceiptTemplate>>> PostReceiptTemplate(ReceiptTemplateRequest request)
		{
			var service = _serviceProvider.GetRequiredService<IReceiptTemplateService>();
			var result = await service.CreateAsync(request);
			return result;
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteReceiptTemplate(string id)
		{
			var service = _serviceProvider.GetRequiredService<IReceiptTemplateService>();
			var result = await service.DeleteAsync(Guid.Parse(id));
			return result;
		}

		
	}
}
