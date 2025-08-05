using Microsoft.AspNetCore.Server.IISIntegration;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using System.Net;

namespace PaymentGatewayPortal.Services
{
	public interface ITerminalService : IBaseService<Terminal, TerminalRequest>
	{

	}
	public class TerminalService(IServiceProvider serviceProvider, ILogger<BaseService<Terminal, TerminalRequest>> logger) : BaseService<Terminal, TerminalRequest>(serviceProvider, logger), ITerminalService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		protected override Terminal ConvertRequestToEntity(TerminalRequest request, Terminal? existingEntity = null)
		{
			existingEntity ??= new Terminal
			{
				Id = Guid.NewGuid() 
			};
			existingEntity.BankId = Guid.Parse(request.BankId);
			existingEntity.Name = request.Name;
			existingEntity.Address = request.Address;
			existingEntity.Status = request.Status;
			existingEntity.IsDefault = request.IsDefault;
			existingEntity.MerchantId = Guid.Parse(request.MerchantId);
			existingEntity.BankAccountName = request.BankAccountName;
			existingEntity.OwnerId = request.OwnerId;

			return existingEntity;
		}
	}
}
