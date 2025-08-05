using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;

namespace PaymentGatewayPortal.Repositories
{
	public interface ISettingRepository : IBaseRepository<Setting>
	{
		Task<bool> IsExistSettingAsync(string group, string name);

		Task<string> GetValueByKeyAsync(string key);
	}

	public class SettingRepository(PaymentGatewayDbContext context) : BaseRepository<Setting>(context), ISettingRepository
	{
		private readonly PaymentGatewayDbContext _context = context;

		public async Task<bool> IsExistSettingAsync(string group, string name)
		{
			return await _context.Setting.AnyAsync(x => x.Group.ToLower() == group.ToLower() && x.Key.ToLower() == name.ToLower());
		}

		public async Task<string> GetValueByKeyAsync(string key)
		{
			var setting = await _context.Setting.Select(x => new Setting { Key = x.Key, Value = x.Value }).FirstOrDefaultAsync(x => x.Key == key);
			return setting != null ? setting.Value : string.Empty;
		}
	}
}
