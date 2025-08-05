using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Repositories;

namespace PaymentGatewayPortal.Services
{
	public interface ITransactionLogService : IBaseService<TransactionLog, TransactionLogRequest>
	{
		Task<TransactionLog> GetByOrderId(Guid orderId);
	}
	public class TransactionLogService(IServiceProvider serviceProvider, ILogger<BaseService<TransactionLog, TransactionLogRequest>> logger) : BaseService<TransactionLog, TransactionLogRequest>(serviceProvider, logger), ITransactionLogService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		protected override TransactionLog ConvertRequestToEntity(TransactionLogRequest request, TransactionLog? existingEntity = null)
		{
			existingEntity ??= new TransactionLog
			{
				Id = Guid.NewGuid()
			};
			existingEntity.MerchantId = request.MerchantId;
			existingEntity.SmsReceivedTime = request.SmsReceivedTime;
			existingEntity.SmsBody = request.SmsBody;
			existingEntity.TransferBank = request.TransferBank;
			existingEntity.OwnerId = request.OwnerId;
			existingEntity.TransferAccount = request.TransferAccount;
			existingEntity.ReceiveAccount = request.ReceiveAccount;
			existingEntity.ReceiveBank = request.ReceiveBank;
			existingEntity.Amount = request.Amount;
			existingEntity.OrderId = request.OrderId;
			existingEntity.Note = request.Note;
			existingEntity.TransferTime = request.TransferTime;
			existingEntity.PayAccountId = request.PayAccountId;
			return existingEntity;
		}

		public async Task<TransactionLog> GetByOrderId(Guid orderId)
		{
			var repoTransactionLog = _serviceProvider.GetService<ITransactionLogRepository>();
			return await repoTransactionLog.GetByOrderId(orderId);
		}
	}
}
