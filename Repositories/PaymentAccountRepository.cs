using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;

namespace PaymentGatewayPortal.Repositories
{
	public interface IPaymentAccountRepository : IBaseRepository<PaymentAccount>
	{
		Task<PaymentAccount> GetDefaultAccountAsync(Guid merchantId);
	}

	public class PaymentAccountRepository(PaymentGatewayDbContext context) : BaseRepository<PaymentAccount>(context), IPaymentAccountRepository
	{
		private readonly PaymentGatewayDbContext _context = context;

		public async Task<PaymentAccount> GetDefaultAccountAsync(Guid merchantId)
		{
			return await _context.PaymentAccount.FirstOrDefaultAsync(x => x.MerchantId == merchantId && x.IsDefault == true);
		}
	}

}
