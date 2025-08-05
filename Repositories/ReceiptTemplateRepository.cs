using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;

namespace PaymentGatewayPortal.Repositories
{
	public interface IReceiptTemplateRepository : IBaseRepository<ReceiptTemplate>
	{
		Task<ReceiptTemplate> GetDefaultTemplateByMerchantAsync(Guid merchantId);
	}
	
    public class ReceiptTemplateRepository(PaymentGatewayDbContext context) : BaseRepository<ReceiptTemplate>(context), IReceiptTemplateRepository
	{
        private readonly PaymentGatewayDbContext _context = context;

		public async Task<ReceiptTemplate> GetDefaultTemplateByMerchantAsync(Guid merchantId)
		{
			var template = await _context.ReceiptTemplate.FirstOrDefaultAsync();
			return template;
		}
	}
}
