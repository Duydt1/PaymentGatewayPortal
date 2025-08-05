using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;

namespace PaymentGatewayPortal.Services
{
	public interface ISettingService : IBaseService<Setting, SettingRequest>
	{
		Task<string> GetSettingValueByKeyAsync(string settingKey);
	}
	public class SettingService(IServiceProvider serviceProvider, ILogger<BaseService<Setting, SettingRequest>> logger) : BaseService<Setting, SettingRequest>(serviceProvider, logger), ISettingService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		protected override Setting ConvertRequestToEntity(SettingRequest request, Setting? existingEntity = null)
		{
			existingEntity ??= new Setting
			{
				Id = Guid.NewGuid()
			};
			existingEntity.Group = request.Group;
			existingEntity.Key = request.Key;
			existingEntity.Value = request.Value;
			existingEntity.Description = request.Description;
			existingEntity.OwnerId = request.OwnerId;
			existingEntity.IsActive = request.IsActive;
			return existingEntity;
		}
		public override async Task<BaseApiResponse<Setting>> CreateAsync(SettingRequest request)
		{
			var result = new BaseApiResponse<Setting>();
			try
			{
				var entity = ConvertRequestToEntity(request);
				var repository = _serviceProvider.GetService<ISettingRepository>();

				if (string.IsNullOrEmpty(request.Group))
				{
					result.IsSuccess = false;
					result.Message = $"Group is required";
					result.Status = ApiStatus.Error.ToString();
					return result;
				}

				if (string.IsNullOrEmpty(request.Key))
				{
					result.IsSuccess = false;
					result.Message = $"Key is required";
					result.Status = ApiStatus.Error.ToString();
					return result;
				}

				if (await repository.IsExistSettingAsync(request.Group, request.Key))
				{
					result.IsSuccess = false;
					result.Message = $"Key {request.Key} in this group {request.Group} already exists";
					result.Status = ApiStatus.Error.ToString();
					return result;
				}

				await repository.CreateAsync(entity);

				result.Status = ApiStatus.Success.ToString();
				result.IsSuccess = true;
				result.Data = entity;
			}
			catch (Exception ex)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = ex.Message;
			}
			return result;
		}

		public async Task<string> GetSettingValueByKeyAsync(string settingKey)
		{
			var repoSetting = _serviceProvider.GetService<ISettingRepository>();
			return await repoSetting.GetValueByKeyAsync(settingKey);
		}
	}
}
