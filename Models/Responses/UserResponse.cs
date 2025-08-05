namespace PaymentGatewayPortal.Models.Responses
{
	public class UserResponse
	{
		public string Id { get; set; }
		public string Username { get; set; }
		public string Email { get; set; }
		public string FullName { get; set; }
		public string PhoneNumber {  get; set; }
		public string MerchantId {  get; set; }
		public string[]? Roles { get; set; }
		
	}
}
