using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;

namespace PaymentGatewayPortal.Repositories
{
	public interface ISmsLogRepository : IBaseRepository<SmsLog>
	{

	}

	public class SmsLogRepository(PaymentGatewayDbContext context) : BaseRepository<SmsLog>(context), ISmsLogRepository
	{
		private readonly PaymentGatewayDbContext _context = context;

	}
}
