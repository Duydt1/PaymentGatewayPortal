using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;

namespace PaymentGatewayPortal.Repositories
{
	public interface IMerchantRepository : IBaseRepository<Merchant>
	{
		Task AddSecretKeyAsync(string username, string secretKey);
		Task<Merchant> GetByShortNameAsync(string shortName);
		Task<bool> CheckExistEmail(string email);
		Task<bool> CheckExistName(string name);
	}

	public class MerchantRepository(PaymentGatewayDbContext context) : BaseRepository<Merchant>(context), IMerchantRepository
	{
		private readonly PaymentGatewayDbContext _context = context;

		public async Task<Merchant> GetByShortNameAsync(string shortName)
		{
			return await _context.Merchant.Select(x => new Merchant
			{
				Id = x.Id,
				ShortName = x.ShortName,
				Username = x.Username,
				SecretKey = x.SecretKey,
			}).Where(x => x.ShortName == shortName).FirstOrDefaultAsync();
		}

		public async Task<bool> CheckExistEmail(string email)
		{
			var entity = await _context.Merchant.FirstOrDefaultAsync(x => x.ContactEmail == email);
			return entity != null;
		}

		public async Task<bool> CheckExistName(string name)
		{
			var entity = await _context.Merchant.FirstOrDefaultAsync(x => x.Name == name || x.ShortName == name);
			return entity != null;
		}

		public async Task AddSecretKeyAsync(string shortName, string secretKey)
		{
			var entity = await _context.Merchant.FirstOrDefaultAsync(x => x.ShortName == shortName);
			if (entity != null)
			{
				entity.Username = "MB_" + shortName;
				entity.SecretKey = secretKey;
				await _context.SaveChangesAsync();
			}
		}
	}
}
