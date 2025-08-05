using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;

namespace PaymentGatewayPortal.Repositories
{
	public interface IOrderDetailRepository : IBaseRepository<OrderDetail>
	{
		Task<List<OrderDetail>> GetListByOrderId(Guid orderId);
	}

	public class OrderDetailRepository(PaymentGatewayDbContext context) : BaseRepository<OrderDetail>(context), IOrderDetailRepository
	{
		private readonly PaymentGatewayDbContext _context = context;

		public async Task<List<OrderDetail>> GetListByOrderId(Guid orderId)
		{
			var details = await _context.OrderDetail.Where(x => x.OrderId == orderId).ToListAsync();
			return details;
		}

		//protected override IQueryable<OrderDetail> SearchKeyFilter(IQueryable<OrderDetail> query, BaseFilterRequest filterRequest)
		//{
		//	throw new NotImplementedException();
		//}
	}
	
}
