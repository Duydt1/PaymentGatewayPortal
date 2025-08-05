using System.Text.Json.Serialization;

namespace PaymentGatewayPortal.Models.Requests
{
	public class SmsReceivedRequest
	{
		[JsonPropertyName("type")]
		public string Type { get; set; }

		[JsonPropertyName("senderPhoneNumber")]
		public string SenderPhoneNumber { get; set; }

		[JsonPropertyName("title")]
		public string Title { get; set; }

		[JsonPropertyName("messageBody")]
		public string MessageBody { get; set; }

		[JsonPropertyName("timestamp")]
		public string Timestamp { get; set; }
	}
}
