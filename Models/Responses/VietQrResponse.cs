namespace PaymentGatewayPortal.Models.Responses
{
	public class VietQrResponse
	{
		public string code {  get; set; }
		public string desc { get; set; }
		public VietQrData data { get; set; }
	}
	public class VietQrData
	{
		public string acpId { get; set; }
		public string accountName { get; set; }
		public string qrCode { get; set; }
		public string qrDataURL { get; set; }
	}
}
