namespace PaymentGatewayPortal.Datas.Entities
{
	public class SmsLog : BaseEntity
	{
		public string? Type { get; set; }

		public string? SenderPhoneNumber { get; set; }

		public string? Title { get; set; }

		public string? MessageBody { get; set; }

		public string? Timestamp { get; set; }
	}
}
