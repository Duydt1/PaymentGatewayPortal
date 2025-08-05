using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Services;

namespace PaymentGatewayPortal.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class TestsController(IServiceProvider serviceProvider, UserContext userContext) : ControllerBase
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly UserContext _userContext = userContext;

		// GET: api/Orders
		[HttpPost]
		public async Task<IActionResult> GetOrder([FromBody] TestModel request)
		{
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

			var orderBillNumber = SettingExtensions.ExtractValue(request.MessBody, orderStartKeyword, orderEndKeyword, tranferStartContent);
			var amount = decimal.Parse(SettingExtensions.ExtractValue(request.MessBody, amountStartKeyword, amountEndKeyword, string.Empty));

			var transfer = SettingExtensions.ExtractValue(request.MessBody, transferBankStart, transferBankEnd, tranferStartContent);


			var orderService = _serviceProvider.GetService<IOrderService>();
			var order = await orderService.GetOrderByBillNumber($"{orderStartKeyword}{orderBillNumber}{orderEndKeyword}");

			var paymentAccountService = _serviceProvider.GetService<IPaymentAccountService>();
			var paymentAccount = await paymentAccountService.GetDefaultAccountAsync(order.MerchantId.Value);

			var transactionService = _serviceProvider.GetService<ITransactionLogService>();
			await transactionService.CreateAsync(new TransactionLogRequest
			{
				Amount = amount,
				OrderId = order.Id,
				OwnerId = order.OwnerId,
				ReceiveAccount = paymentAccount.BankAccountNumber,
				MerchantId = order.MerchantId,
				PayAccountId = paymentAccount.Id,
				TransferTime = DateTime.UtcNow,
				SmsReceivedTime = DateTime.UtcNow,
				SmsBody = request.MessBody,
				TransferAccount = transfer,
			});

			return Ok();
		}


	
	}
}
