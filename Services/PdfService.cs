using NetTopologySuite.Algorithm;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using RazorLight;

namespace PaymentGatewayPortal.Services
{
	public interface IPdfService
	{
		Task<BaseApiResponse<byte[]>> GenerateInvoicePdfAsync(Order order);
	}
	public class PdfService(IServiceProvider serviceProvider): IPdfService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		public async Task<BaseApiResponse<byte[]>> GenerateInvoicePdfAsync(Order order)
		{
			var result = new BaseApiResponse<byte[]>();
			try
			{
				var repoTemplate = _serviceProvider.GetService<IReceiptTemplateRepository>();
				var template = await repoTemplate.GetDefaultTemplateByMerchantAsync(order.MerchantId ?? Guid.Empty);

				if (template == null)
				{
					return result;
				}

				var model = new { Order = order };
				var razorEngine = new RazorLightEngineBuilder()
				.UseMemoryCachingProvider()
				.Build();
				var html = await razorEngine.CompileRenderStringAsync("invoice", template.Content, model);

				result.Data = HtmlToPdfConverter.Convert(html);
				result.IsSuccess = true;
				result.Status = ApiStatus.Success.ToValueString();
			}
			catch (Exception ex)
			{
				result.Status = ApiStatus.Error.ToValueString();
				result.Message = ex.Message;
			}
			return result;
		}
	}
}
