using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using System.Net.WebSockets;

namespace PaymentGatewayPortal.Services
{
	public interface ISmsLogService : IBaseService<SmsLog, SmsLogRequest>
	{
	}
	public class SmsLogService(IServiceProvider serviceProvider, ILogger<SmsLogService> logger) : BaseService<SmsLog, SmsLogRequest>(serviceProvider, logger), ISmsLogService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly ILogger<SmsLogService> _logger = logger;

		protected override SmsLog ConvertRequestToEntity(SmsLogRequest request, SmsLog? existingEntity = null)
		{
			existingEntity ??= new SmsLog
			{
				Id = Guid.NewGuid()
			};
			existingEntity.Type = request.Type;
			existingEntity.SenderPhoneNumber = request.SenderPhoneNumber;
			existingEntity.Title = request.Title;
			existingEntity.MessageBody = request.MessageBody;
			existingEntity.Timestamp = request.Timestamp;
			return existingEntity;
		}

		public override async Task<BaseApiResponse<SmsLog>> CreateAsync(SmsLogRequest request)
		{
			var result = new BaseApiResponse<SmsLog>();
			try
			{
				var entity = ConvertRequestToEntity(request);
				var repository = _serviceProvider.GetService<ISmsLogRepository>();

				await repository.CreateAsync(entity);

				var repoSetting = _serviceProvider.GetService<ISettingService>();
				var settings = await repoSetting.GetAllAsync();
				var dicSettings = settings.Data.ToDictionary(x => x.Key, x => x.Value);

				var orderStartKeyword = dicSettings[SettingKey.OrderIdStartKeyword.ToString()];
				var orderEndKeyword = dicSettings[SettingKey.OrderIdEndKeyword.ToString()];

				var amountStartKeyword = dicSettings[SettingKey.AmountStartKeyword.ToString()];
				var amountEndKeyword = dicSettings[SettingKey.AmountEndKeyword.ToString()];

				var tranferStartContent = dicSettings[SettingKey.TranferStartContent.ToString()];

				var transferBankStart = dicSettings[SettingKey.TransferBankStartKeyword.ToString()];
				var transferBankEnd = dicSettings[SettingKey.TransferBankEndKeyword.ToString()];

				var orderBillNumber = SettingExtensions.ExtractValue(request.MessageBody, orderStartKeyword, orderEndKeyword, tranferStartContent);
				var amount = decimal.Parse(SettingExtensions.ExtractValue(request.MessageBody, amountStartKeyword, amountEndKeyword, string.Empty));

				var transfer = SettingExtensions.ExtractValue(request.MessageBody, transferBankStart, transferBankEnd, tranferStartContent);


				var orderService = _serviceProvider.GetService<IOrderService>();
				var order = await orderService.GetOrderByBillNumber($"{orderStartKeyword}{orderBillNumber}{orderEndKeyword}");

				var paymentAccountService = _serviceProvider.GetService<IPaymentAccountService>();
				var paymentAccount = await paymentAccountService.GetDefaultAccountAsync(order.MerchantId.Value);

				var transactionService = _serviceProvider.GetService<ITransactionLogService>();
				var tranLog = await transactionService.CreateAsync(new TransactionLogRequest
				{
					Amount = amount,
					OrderId = order.Id,
					OwnerId = order.OwnerId,
					ReceiveAccount = paymentAccount.BankAccountNumber,
					MerchantId = order.MerchantId,
					PayAccountId = paymentAccount.Id,
					TransferTime = DateTime.UtcNow,
					SmsReceivedTime = DateTime.UtcNow,
					SmsBody = request.MessageBody,
					TransferAccount = transfer,
				});

				result.Status = ApiStatus.Success.ToString();
				result.IsSuccess = true;
				result.Data = entity;

				var cacheService = _serviceProvider.GetService<IRedisCacheService>();
				await cacheService.SetCacheAsync("BillNumber_" + order.BillNumber, tranLog.Data, TimeSpan.FromDays(1));
				
			}
			catch (Exception ex)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = ex.Message;
				_logger.LogInformation("Lỗi tạo bản ghi Sms: {error}", ex.Message);

			}
			return result;
		}
	}
}
