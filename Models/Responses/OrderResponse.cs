using PaymentGatewayPortal.Models.Requests;

namespace PaymentGatewayPortal.Models.Responses
{
	public class OrderResponse
	{
		public string? Id { get; set; }
		public string? Name { get; set; }
		public string? Code { get; set; }
		public int? Status { get; set; }

		public string? TerminalId { get; set; }

		public long? TransactionAmount { get; set; }

		public long? DiscountAmount { get; set; }

		public string? BillNumber { get; set; }

		public string? ReferenceLabelCode { get; set; }

		public string? TransactionPurpose { get; set; }
		public string? MerchantId { get; set; }

		public List<OrderDetailResponseModel> Details { get; set; }
	}

	public class OrderDetailResponseModel
	{
		public string? Id { get; set; }
		public string? Name { get; set; }
		public string? Code { get; set; }
		public string? OrderId { get; set; }
		public string? ProductCode { get; set; }
		public string? ProductName { get; set; }
		public decimal Quantity { get; set; }
		public string? Unit { get; set; }
		public long? Price { get; set; }
		public long? Total { get; set; }
		public long? DiscountAmount { get; set; }
		public long? TotalAfterDiscount { get; set; }
	}
}
