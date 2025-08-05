using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Models.Requests
{
	public class OrderRequest : BaseRequest
	{
		public int? Status { get; set; }

		public string? TerminalId { get; set; }

		public decimal? TransactionAmount { get; set; }

		public decimal? DiscountAmount { get; set; }

		public string? BillNumber { get; set; }

		public string? ReferenceLabelCode { get; set; }

		public string? TransactionPurpose { get; set; }
		public Guid? MerchantId { get; set; }

		public List<OrderDetailRequest> Details { get; set; }	
	}
}
