using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;

namespace PaymentGatewayPortal.Services
{
	public interface IReceiptTemplateService : IBaseService<ReceiptTemplate, ReceiptTemplateRequest>
	{
		Task<BaseApiResponse<ReceiptTemplate>> GetReceiptTemplateAsync();
	}
	public class ReceiptTemplateService(IServiceProvider serviceProvider, ILogger<BaseService<ReceiptTemplate, ReceiptTemplateRequest>> logger) : BaseService<ReceiptTemplate, ReceiptTemplateRequest>(serviceProvider, logger), IReceiptTemplateService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		
		protected override ReceiptTemplate ConvertRequestToEntity(ReceiptTemplateRequest request, ReceiptTemplate? existingEntity = null)
		{
			existingEntity ??= new ReceiptTemplate
			{
				Id = Guid.NewGuid() 
			};
			existingEntity.Content = request.Content;
			existingEntity.OwnerId = request.OwnerId;

			return existingEntity;
		}

		public async Task<BaseApiResponse<ReceiptTemplate>> GetReceiptTemplateAsync()
		{
			var result = new BaseApiResponse<ReceiptTemplate>();
			var repo = _serviceProvider.GetService<IReceiptTemplateRepository>();
			var lst = await repo.GetAllAsync();
			result.IsSuccess = true;
			if (lst == null)
			{
				result.Data = new ReceiptTemplate();
				return result;
			}
			result.Data = lst.FirstOrDefault();
			return result;
		}

	}
}
