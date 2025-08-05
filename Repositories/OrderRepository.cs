using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;

namespace PaymentGatewayPortal.Repositories
{
	public interface IOrderRepository : IBaseRepository<Order>
	{
		Task<Order> GetOrderByBillNumberAsync(string billNumber);
		Task<Order> UpdateFtCode(string billNumber, string ftCode);
	}

	public class OrderRepository(PaymentGatewayDbContext context) : BaseRepository<Order>(context), IOrderRepository
	{
		private readonly PaymentGatewayDbContext _context = context;


		public async Task<Order> GetOrderByBillNumberAsync(string billNumber)
		{
			var order = await _context.Order.Where(x => x.BillNumber == billNumber).FirstOrDefaultAsync();
			return order;
		}

		public async Task<Order> UpdateFtCode(string billNumber, string ftCode)
		{
			var order = await _context.Order.Where(x => x.BillNumber == billNumber).FirstOrDefaultAsync();
			order.FtCode = ftCode;
			await _context.SaveChangesAsync();
			return order;
		}

		protected override IQueryable<Order> ApplyFilter(IQueryable<Order> query, BaseFilterRequest filterRequest)
		{
			if (!string.IsNullOrEmpty(filterRequest.SearchTerm))
			{
				query = query.Where(x => x.BillNumber.Contains(filterRequest.SearchTerm) || x.Code.Contains(filterRequest.SearchTerm));
			}
			if (filterRequest.FromDate.HasValue)
			{
				query = query.Where(e => e.CreatedDate >= filterRequest.FromDate.Value);
			}

			if (filterRequest.ToDate.HasValue)
			{
				query = query.Where(e => e.CreatedDate <= filterRequest.ToDate.Value);
			}

			if (filterRequest.OwnerId != null)
			{
				query = query.Where(e => e.OwnerId == filterRequest.OwnerId);
			}


			return query;
		}
	}

}
