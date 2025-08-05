using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;

namespace PaymentGatewayPortal.Repositories
{
	public interface ITransactionLogRepository : IBaseRepository<TransactionLog>
	{
		Task<TransactionLog> GetByOrderId(Guid orderId);
	}

	public class TransactionLogRepository(PaymentGatewayDbContext context) : BaseRepository<TransactionLog>(context), ITransactionLogRepository
	{
		private readonly PaymentGatewayDbContext _context = context;

		public async Task<TransactionLog> GetByOrderId(Guid orderId)
		{
			var entity = await _context.TransactionLog.FirstOrDefaultAsync(x => x.OrderId == orderId);
			return entity;
		}

	}

}
