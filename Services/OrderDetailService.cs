using Microsoft.CodeAnalysis.CSharp.Syntax;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;

namespace PaymentGatewayPortal.Services
{
	public interface IOrderDetailService : IBaseService<OrderDetail, OrderDetailRequest>
	{
		Task<BaseApiResponse<List<OrderDetail>>> GetListByOrderId(Guid orderId);
	}
	public class OrderDetailService(IServiceProvider serviceProvider, ILogger<BaseService<OrderDetail, OrderDetailRequest>> logger) : BaseService<OrderDetail, OrderDetailRequest>(serviceProvider, logger), IOrderDetailService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		protected override OrderDetail ConvertRequestToEntity(OrderDetailRequest request, OrderDetail? existingEntity)
		{

			existingEntity ??= new OrderDetail
			{
				Id = Guid.NewGuid()
			};
			existingEntity.OrderId = Guid.Parse(request.OrderId);
			existingEntity.ProductCode = request.ProductCode;
			existingEntity.ProductName = request.ProductName;
			existingEntity.Quantity = request.Quantity;
			existingEntity.Unit = request.Unit;
			existingEntity.DiscountAmount = request.DiscountAmount;
			existingEntity.Price = request.Price;
			existingEntity.Total = request.Total ;
			existingEntity.OwnerId = request.OwnerId;
			existingEntity.TotalAfterDiscount = request.TotalAfterDiscount;
			return existingEntity;
		}

		public async Task<BaseApiResponse<List<OrderDetail>>> GetListByOrderId(Guid orderId)
		{
			var result = new BaseApiResponse<List<OrderDetail>>();
			try
			{
				var repo = _serviceProvider.GetService<IOrderDetailRepository>();
				var details = await repo.GetListByOrderId(orderId);
				result.Data = details;
				result.Status = ApiStatus.Success.ToString();
				result.IsSuccess = true;
			}
			catch (Exception ex)
			{
				result.Message = ex.Message;
				result.Status = ApiStatus.Error.ToString();
			}
			return result;
		}
	}
}
