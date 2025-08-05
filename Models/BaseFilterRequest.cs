namespace PaymentGatewayPortal.Models
{
	public class BaseFilterRequest
	{
		public string? SearchTerm { get; set; }
		public DateTime? FromDate { get; set; } 
		public DateTime? ToDate { get; set; } 
		public int? Status { get; set; } 
		public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 10;
		public Guid? OwnerId { get; set; }
		public bool IsAdmin { get; set; }
	}
}
