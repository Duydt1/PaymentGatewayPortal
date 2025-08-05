namespace PaymentGatewayPortal.Models
{
	public class BaseRequest
	{
		public string? Id { get; set; } 
		public string? Name { get; set; }
		public string? Code { get; set; }
		public Guid? OwnerId { get; set; }
	}
}
