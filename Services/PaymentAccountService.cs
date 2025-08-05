using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Repositories;

namespace PaymentGatewayPortal.Services
{
	public interface IPaymentAccountService : IBaseService<PaymentAccount, PaymentAccountRequest>
	{
		Task<PaymentAccount> GetDefaultAccountAsync(Guid merchantId);
	}
	public class PaymentAccountService(IServiceProvider serviceProvider, ILogger<BaseService<PaymentAccount, PaymentAccountRequest>> logger) : BaseService<PaymentAccount, PaymentAccountRequest>(serviceProvider, logger), IPaymentAccountService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		protected override PaymentAccount ConvertRequestToEntity(PaymentAccountRequest request, PaymentAccount? existingEntity = null)
		{
			existingEntity ??= new PaymentAccount
			{
				Id = Guid.NewGuid()
			};
			existingEntity.BankAccountName = request.BankAccountName;
			existingEntity.BankAccountNumber = request.BankAccountNumber;
			existingEntity.BankId = !string.IsNullOrEmpty(request.BankId) ? Guid.Parse(request.BankId) : null;
			existingEntity.OwnerId = request.OwnerId;
			existingEntity.IsDefault = request.IsDefault;
			existingEntity.MerchantId = !string.IsNullOrEmpty(request.MerchantId) ? Guid.Parse(request.MerchantId) : null;
			return existingEntity;
		}

		public async Task<PaymentAccount> GetDefaultAccountAsync(Guid merchantId)
		{
			var repoPaymentAccount = _serviceProvider.GetService<IPaymentAccountRepository>();
			return await repoPaymentAccount.GetDefaultAccountAsync(merchantId);
		}
	}
}
