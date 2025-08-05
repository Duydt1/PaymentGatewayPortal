using Newtonsoft.Json.Linq;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using System.Text;
using System.Text.Json;

namespace PaymentGatewayPortal.Services
{
	public interface IUnpaidOrderService : IBaseService<Order, OrderRequest>
	{


	}
	public class UnpaidOrderService(IServiceProvider serviceProvider, ILogger<BaseService<Order, OrderRequest>> logger) : BaseService<Order, OrderRequest>(serviceProvider, logger), IUnpaidOrderService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly ILogger<BaseService<Order, OrderRequest>> _logger = logger;

		protected override Order ConvertRequestToEntity(OrderRequest request, Order? existingEntity = null)
		{
			existingEntity ??= new Order
			{
				Id = Guid.NewGuid()
			};
			existingEntity.Code = request.Code;
			existingEntity.Status = request.Status;
			existingEntity.TerminalId = !string.IsNullOrEmpty(request.TerminalId) ? Guid.Parse(request.TerminalId) : null;
			existingEntity.MerchantId = request.MerchantId;
			existingEntity.TransactionAmount = request.TransactionAmount;
			existingEntity.DiscountAmount = request.DiscountAmount;
			existingEntity.BillNumber = request.BillNumber;
			existingEntity.OwnerId = request.OwnerId;
			existingEntity.ReferenceLabelCode = request.ReferenceLabelCode;
			existingEntity.TransactionPurpose = request.TransactionPurpose;
			return existingEntity;
		}

		public async Task<Order> GetOrderByBillNumber(string billNumver)
		{
			var repoOrder = _serviceProvider.GetService<IOrderRepository>();
			return await repoOrder.GetOrderByBillNumberAsync(billNumver);
		}

		public virtual async Task<BaseApiResponse<IEnumerable<Order>>> GetAllAsync(BaseFilterRequest filter)
		{
			var repository = _serviceProvider.GetRequiredService<IUnpaidOrderRepository>();
			var (items, totalItems) = await repository.GetListAsync(filter);

			return new BaseApiResponse<IEnumerable<Order>>
			{
				Status = ApiStatus.Success.ToString(),
				Data = items,
				IsSuccess = totalItems > 0,
				TotalItems = totalItems

			};
		}


	}
}
