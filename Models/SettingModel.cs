namespace PaymentGatewayPortal.Models
{
	public class ApiSetting
	{
		public string SyncBankUrl { get; set; }
		public string BaseUrl { get; set; }
		public ApiEndpoints ApiEndpoints { get; set; }
		public string Username { get; set; }
		public string Password { get; set; }
	}

	public class ApiEndpoints
	{
		public string Token { get; set; }
		public string Merchants { get; set; }
		public string Terminals { get; set; }
		public string SyncMerchant { get; set; }
		public string SyncTerminalNonOTP { get; set; }
		public string SyncTerminalOTP { get; set; }
		public string VerifySyncTerminalOTP { get; set; }
		public string CreateQrCode { get; set; }
		public string CreatQrCodeID { get; set; }
		public string CheckOrder { get; set; }
		public string MerchantOrderUpdate { get; set; }
	}

	public class JwtSetting
	{
		public string SecretKey { get; set; }
		public string Issuer { get; set; }
		public string Audience { get; set; }
		public string ExpiryMinutes { get; set; }
	}
}
