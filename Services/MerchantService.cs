using Azure.Core;
using NuGet.Packaging.Signing;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using System;

namespace PaymentGatewayPortal.Services
{
	public interface IMerchantService : IBaseService<Merchant, MerchantRequest>
	{
		Task<BaseApiResponse<Merchant>> AddSecretKeyAsync(MerchantRequest request);
		Task CreateUserAccountAsync(Merchant merchant);
	}
	public class MerchantService(IServiceProvider serviceProvider, ILogger<BaseService<Merchant, MerchantRequest>> logger) : BaseService<Merchant, MerchantRequest>(serviceProvider, logger), IMerchantService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly ILogger<BaseService<Merchant, MerchantRequest>> _logger = logger;

		protected override Merchant ConvertRequestToEntity(MerchantRequest request, Merchant? existingEntity = null)
		{
			existingEntity ??= new Merchant
			{
				Id = Guid.NewGuid()
			};
			existingEntity.Name = request.Name;
			existingEntity.Identity = request.Identity;
			existingEntity.PaymentType = (int)PaymentType.Merchant;
			existingEntity.Password = request.Password;
			existingEntity.ShortName = request.ShortName;
			existingEntity.Username = string.IsNullOrEmpty(request.Username) ? request.ShortName : request.Username;
			existingEntity.Address = request.Address;
			existingEntity.ContactName = request.ContactName;
			existingEntity.ContactEmail = request.ContactEmail;
			existingEntity.ContactPhone = request.ContactPhone;
			existingEntity.WebhookUrl = request.WebhookUrl;
			existingEntity.SecretKey = request.SecretKey;
			existingEntity.OwnerId = request.OwnerId;
			existingEntity.TemplateId = !string.IsNullOrEmpty(request.TemplateId) ? Guid.Parse(request.TemplateId) : null;
			return existingEntity;
		}
		public async Task<BaseApiResponse<Merchant>> AddSecretKeyAsync(MerchantRequest request)
		{
			var result = new BaseApiResponse<Merchant>();
			var repo = _serviceProvider.GetService<IMerchantRepository>();
			var merchant = await repo.GetByIdAsync(Guid.Parse(request.Id));
			merchant.SecretKey = request.SecretKey;
			await repo.UpdateAsync(merchant);
			result.Status = ApiStatus.Success.ToString();
			return result;
		}
		
		public override async Task<BaseApiResponse<Merchant>> CreateAsync(MerchantRequest request)
		{
			var result = new BaseApiResponse<Merchant>();
			try
			{
				var repository = _serviceProvider.GetService<IMerchantRepository>();

				if (await repository.CheckExistEmail(request.ContactEmail))
				{
					result.IsSuccess = false;
					result.Message = "Email already exists";
					_logger.LogWarning("{Email} already exists", request.ContactEmail);
					result.Status = ApiStatus.Error.ToString();
					return result;
				}

				if (await repository.CheckExistName(request.Name))
				{
					result.IsSuccess = false;
					result.Message = "Name already exists.";
					_logger.LogWarning("{Name} already exists", request.Name);
					result.Status = ApiStatus.Error.ToString();
					return result;
				}

				if (string.IsNullOrEmpty(request.ShortName))
				{
					var shortName = new string(request.Name
								   .Split(' ', StringSplitOptions.RemoveEmptyEntries)
								   .Select(word => word[0])
								   .ToArray())
								   .ToUpper();
					const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
					var random = new Random();
					var randomChars = new string(Enumerable.Repeat(chars, 3)
						.Select(s => s[random.Next(s.Length)]).ToArray());
					request.ShortName = shortName + randomChars;
				}

				// Convert TRequest to TEntity
				var entity = ConvertRequestToEntity(request);
				await repository.CreateAsync(entity);
				await CreatePaymentAccountAsync(request, entity.Id);

				result.Status = ApiStatus.Success.ToString();
				result.IsSuccess = true;
				result.Data = entity;

				await CreateUserAccountAsync(entity);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Error creating Merchant: {ex.Message}");
				result.Status = ApiStatus.Error.ToString();
				result.Message = ex.Message;
			}
			return result;
		}

		private async Task CreatePaymentAccountAsync(MerchantRequest request, Guid merchantId)
		{
			var repoBank = _serviceProvider.GetService<IBankRepository>();
			var bank = await repoBank.GetBankByCodeAsync(request.BankCode);
			var repoPaymentAccount = _serviceProvider.GetService<IPaymentAccountRepository>();
			await repoPaymentAccount.CreateAsync(new PaymentAccount
			{
				BankAccountName = request.BankAccountName,
				BankAccountNumber = request.BankAccountNumber,
				MerchantId = merchantId,
				IsDefault = true,
				OwnerId = Guid.Empty,
				BankId = bank.Id,
			});
		}

		public async Task CreateUserAccountAsync(Merchant merchant)
		{
			var userService = _serviceProvider.GetService<IUserService>();
			var result = await userService.CreateUserAsync(new UserRequest
			{
				Email = merchant.ContactEmail,
				FullName = merchant.Name,
				PhoneNumber = merchant.ContactPhone,
				UserName = merchant.ContactEmail,
				MerchantId = merchant.Id,
				Password = merchant.Password ?? "Trananh@2025",
			});

			if (result.IsSuccess)
			{
				var user = result.Data;
				var roleService = _serviceProvider.GetService<IRoleService>();
				await roleService.AssignRoleForUserAsync(new AssignRoleRequest
				{
					RoleName = "User",
					UserId = user.Id,
				});

			}
		}
	}
}
