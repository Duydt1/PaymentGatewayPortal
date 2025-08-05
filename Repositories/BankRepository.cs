using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;

namespace PaymentGatewayPortal.Repositories
{
	public interface IBankRepository : IBaseRepository<Bank>
	{
		Task<Bank> GetBankByCodeAsync(string bankCode);
	}

	public class BankRepository(PaymentGatewayDbContext context) : BaseRepository<Bank>(context), IBankRepository
	{
		private readonly PaymentGatewayDbContext _context = context;

		//protected override IQueryable<Bank> SearchKeyFilter(IQueryable<Bank> query, BaseFilterRequest filterRequest)
		//{
		//	throw new NotImplementedException();
		//}

		public async Task<Bank> GetBankByCodeAsync(string bankCode)
		{
			return await _context.Bank.FirstOrDefaultAsync(x => x.Code == bankCode);
		}
	}
}
