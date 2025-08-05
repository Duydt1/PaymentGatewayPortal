using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;

namespace PaymentGatewayPortal.Repositories
{
	public interface IUnpaidOrderRepository : IBaseRepository<Order>
	{
	}

	public class UnpaidOrderRepository(PaymentGatewayDbContext context) : BaseRepository<Order>(context), IUnpaidOrderRepository
	{
		private readonly PaymentGatewayDbContext _context = context;

		protected override IQueryable<Order> ApplyFilter(IQueryable<Order> query, BaseFilterRequest filterRequest)
		{
			query = query.Where(x => x.TransactionAmount <= 10000);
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
