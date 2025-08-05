namespace PaymentGatewayPortal.Models.Requests
{
	public class SmsLogRequest : BaseRequest
	{
		public string? Type { get; set; }

		public string? SenderPhoneNumber { get; set; }

		public string? Title { get; set; }

		public string? MessageBody { get; set; }

		public string? Timestamp { get; set; }
	}
}
