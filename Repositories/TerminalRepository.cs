using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;

namespace PaymentGatewayPortal.Repositories
{
	public interface ITerminalRepository : IBaseRepository<Terminal>
	{
		Task SynchronizeAsync(Terminal merchant);
		Task<Terminal> GetByTerminalCodeAsync(string id);
	}
	
    public class TerminalRepository(PaymentGatewayDbContext context) : BaseRepository<Terminal>(context), ITerminalRepository
	{
        private readonly PaymentGatewayDbContext _context = context;

        public async Task<Terminal> GetByTerminalCodeAsync(string id)
        {
            return await _context.Set<Terminal>().Select(x => new Terminal
            {
                Id = x.Id,
                MerchantId = x.MerchantId,
                Code = x.Code,
            }).FirstOrDefaultAsync(x => x.Code == id);
        }

        
        public async Task SynchronizeAsync(Terminal terminal)
        {
            var existed = await _context.Set<Terminal>().FirstOrDefaultAsync(x => x.Code == terminal.Code);
            if (existed == null)
            {
                terminal.CreatedDate = DateTime.Now;
                await _context.Set<Terminal>().AddAsync(terminal);
            }
            else
            {
                existed.Name = terminal.Name;
                existed.Address = terminal.Address;
                existed.BankAccountNumber = terminal.BankAccountNumber;
                existed.BankAccountName = terminal.BankAccountName;
                existed.UpdatedDate = DateTime.Now;
            }    
            await _context.SaveChangesAsync();
        }

		//protected override IQueryable<Terminal> SearchKeyFilter(IQueryable<Terminal> query, BaseFilterRequest filterRequest)
		//{
		//	throw new NotImplementedException();
		//}
	}
}
