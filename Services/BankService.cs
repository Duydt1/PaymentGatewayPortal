using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using System.Text.Json;

namespace PaymentGatewayPortal.Services
{
	public interface IBankService : IBaseService<Bank, BankRequest>
	{
		Task SynchronizeBankAsync();
	}
	public class BankService(IOptions<ApiSetting> apiSettings, IServiceProvider serviceProvider, ILogger<BaseService<Bank, BankRequest>> logger) : BaseService<Bank, BankRequest>(serviceProvider, logger), IBankService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly ApiSetting _apiSettings = apiSettings.Value;
		protected override Bank ConvertRequestToEntity(BankRequest request, Bank? existingEntity = null)
		{
			existingEntity ??= new Bank
			{
				Id = Guid.NewGuid()
			};
			existingEntity.Name = request.Name;
			existingEntity.ShortName = request.ShortName;
			existingEntity.Code = request.Code;
			existingEntity.Bin = request.Bin;
			existingEntity.Logo = request.Logo;
			existingEntity.TransferSupported = request.TransferSupported;
			existingEntity.LookupSupported = request.LookupSupported;
			existingEntity.SwiftCode = request.SwiftCode;
			existingEntity.Support = request.Support;
			existingEntity.IsTransfer = request.IsTransfer;
			existingEntity.OwnerId = Guid.Empty;
			return existingEntity;
		}
		public async Task SynchronizeBankAsync()
		{
			var httpClientFactory = _serviceProvider.GetService<IHttpClientFactory>();
			var client = httpClientFactory.CreateClient();

			var request = new HttpRequestMessage(HttpMethod.Get, _apiSettings.SyncBankUrl);
			var response = await client.SendAsync(request);
			if (response.IsSuccessStatusCode)
			{
				var responseContent = await response.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<BankApiResponse>(responseContent, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});
				var repo = _serviceProvider.GetService<IBankRepository>();

				var existingBanks = await repo.GetAllAsync();
				if (existingBanks.Count > 0)
				{
					var dicExistedBank = existingBanks.ToDictionary(x => x.Bin, x => x);
					var banksToUpdate = new List<Bank>();
					var banksToInsert = new List<Bank>();
					foreach (var item in apiResponse.Data)
					{
						if (dicExistedBank.TryGetValue(item.Bin, out var existingBank))
						{
							existingBank.Name = item.Name;
							existingBank.Code = item.Code;
							existingBank.Bin = item.Bin;
							existingBank.ShortName = item.ShortName;
							existingBank.Logo = item.Logo;
							existingBank.TransferSupported = item.TransferSupported;
							existingBank.LookupSupported = item.LookupSupported;
							existingBank.Support = item.Support;
							existingBank.IsTransfer = item.IsTransfer;
							existingBank.SwiftCode = item.SwiftCode;
							existingBank.UpdatedDate = DateTime.Now;
							banksToUpdate.Add(existingBank);
						}
						else
						{
							banksToInsert.Add(new Bank
							{
								Id = Guid.NewGuid(),
								Name = item.Name,
								Code = item.Code,
								Bin = item.Bin,
								ShortName = item.ShortName,
								Logo = item.Logo,
								TransferSupported = item.TransferSupported,
								LookupSupported = item.LookupSupported,
								Support = item.Support,
								IsTransfer = item.IsTransfer,
								SwiftCode = item.SwiftCode,
								CreatedDate = DateTime.Now,
							});
						}
					}
					if (banksToInsert.Any())
						await repo.CreateRangeAsync(banksToInsert);

					if (banksToUpdate.Any())
						await repo.UpdateRangeAsync(banksToUpdate);

					var allBanks = existingBanks.Concat(banksToInsert).ToList();

					var cacheService = _serviceProvider.GetService<IRedisCacheService>();
					var cacheKey = "Banks";
					await cacheService.SetCacheAsync(cacheKey, allBanks, TimeSpan.FromDays(10));
				}

			}
		}
	}
}
