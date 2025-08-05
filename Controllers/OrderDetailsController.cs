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
	public class OrderDetailsController(IServiceProvider serviceProvider) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		//[HttpGet]
		//public async Task<ActionResult<BaseApiResponse<IEnumerable<OrderDetail>>>> GetOrderDetail([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
		//{
		//	var service = _serviceProvider.GetRequiredService<IOrderDetailService>();
		//	var result = await service.GetAllAsync(null, page, pageSize);

		//	return result;
		//}

		[HttpGet("GetListByOrderId/{id}")]
		public async Task<ActionResult<BaseApiResponse<List<OrderDetail>>>> GetByOrderDetailId(string id)
		{
			var service = _serviceProvider.GetRequiredService<IOrderDetailService>();
			var result = await service.GetListByOrderId(Guid.Parse(id));
			return result;
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<BaseApiResponse<OrderDetail>>> GetOrderDetail(string id)
		{
			var service = _serviceProvider.GetRequiredService<IOrderDetailService>();
			var result = await service.GetByIdAsync(Guid.Parse(id));
			return result;
		}


		// PUT: api/OrderDetails/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPut("{id}")]
		public async Task<ActionResult<BaseApiResponse<OrderDetail>>> PutOrderDetail(string id, OrderDetailRequest request)
		{
			var result = new BaseApiResponse<OrderDetail>();
			if (id != request.Id)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Id is invalid";
				return result;
			}
			var service = _serviceProvider.GetRequiredService<IOrderDetailService>();
			result = await service.UpdateAsync(Guid.Parse(id), request);
			return result;
		}

		// POST: api/OrderDetails
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPost]
		public async Task<ActionResult<BaseApiResponse<OrderDetail>>> PostOrderDetail(OrderDetailRequest request)
		{
			var service = _serviceProvider.GetRequiredService<IOrderDetailService>();
			var result = await service.CreateAsync(request);
			return result;
		}

		// DELETE: api/OrderDetails/5
		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseApiResponse<bool>>> DeleteOrderDetail(string id)
		{
			var service = _serviceProvider.GetRequiredService<IOrderDetailService>();
			var result = await service.DeleteAsync(Guid.Parse(id));
			return result;
		}
	}
}
