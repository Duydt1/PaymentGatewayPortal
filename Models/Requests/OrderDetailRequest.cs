using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Models.Requests
{
	public class OrderDetailRequest : BaseRequest
	{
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
