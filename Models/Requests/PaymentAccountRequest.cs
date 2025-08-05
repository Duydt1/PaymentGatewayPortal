using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Models.Requests
{
	public class PaymentAccountRequest: BaseRequest
	{
		public string? BankAccountNumber { get; set; } 

		public string? BankAccountName { get; set; }

		public string? BankId { get; set; }
		public string? MerchantId { get; set; }
		public bool? IsDefault { get; set; }
	}
}
