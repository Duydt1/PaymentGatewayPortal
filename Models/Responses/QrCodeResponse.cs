using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PaymentGatewayPortal.Models.Responses
{
	public class QrCodeResponse
	{
		public string QrCode { get; set; }
		public string QrCodeDataUrl { get; set; }
		public string BankAccountName {  get; set; }
		public string BankAccountNumber {  get; set; }
		public decimal Amout {  get; set; }
		public string BillNumber {  get; set; }
	}
}
