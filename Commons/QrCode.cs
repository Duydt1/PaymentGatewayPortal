using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using QRCoder;
using System.Text;

namespace PaymentGatewayPortal.Commons
{
	public static class QrCode
	{
		public static string GenerateQRCode(string content)
		{
			using var qrGenerator = new QRCodeGenerator();
			using var qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
			using var qrCode = new BitmapByteQRCode(qrCodeData);
			byte[] qrBytes = qrCode.GetGraphic(20);

			return Convert.ToBase64String(qrBytes);
		}

		public static string GenerateQRCode(
									string bankBin,
									string accountNumber,
									string beneficiaryName,
									decimal amount,
									string transactionId = "")
		{
			// Bước 1: Tạo chuỗi EMVCo
			string emvCoString = EmvCoHelper.BuildEmvCoData(
				bankBin: bankBin,
				accountNumber: accountNumber,
				beneficiaryName: beneficiaryName,
				amount: amount,
				city: "HANOI",
				currency: "VND",
				transactionId: transactionId
			);

			// Bước 2: Tạo mã QR từ chuỗi EMVCo
			using var qrGenerator = new QRCodeGenerator();
			using var qrCodeData = qrGenerator.CreateQrCode(emvCoString, QRCodeGenerator.ECCLevel.Q);
			using var qrCode = new BitmapByteQRCode(qrCodeData);
			byte[] qrBytes = qrCode.GetGraphic(20);

			// Bước 3: Trả về Base64 string
			return Convert.ToBase64String(qrBytes);
		}

	}
	public static class EmvCoHelper
	{
		public static string BuildEmvCoData(
			string bankBin,
			string accountNumber,
			string beneficiaryName,
			decimal amount,
			string city = "HANOI",
			string postalCode = "",
			string currency = "VND",
			string countryCode = "VN",
			string transactionId = "")
		{
			// Payload Format Indicator
			string payload = "000201";

			// Payment Network Specific
			string networkSpecific = $"26{(bankBin + accountNumber).Length:D2}{bankBin}{accountNumber}";

			// Merchant Information - QR Code Type: 01 - Static, 11 - Dynamic
			string merchantInfo = "0208QRIBFT01";

			// Transaction Currency
			string currencyCode = ((int)GetCurrencyCode(currency)).ToString("D3");

			string amountSection = "";
			if (amount > 0)
			{
				string amountStr = amount.ToString("F2").Replace(".00", "").PadLeft(8, '0');
				amountSection = $"5303{currencyCode}54{(amountStr.Length):D2}{amountStr}";
			}

			// Country Code
			string countrySection = $"5802{countryCode}";

			// Merchant Name
			string nameSection = $"59{(beneficiaryName.Length):D2}{beneficiaryName}";

			// City
			string citySection = $"60{(city.Length):D2}{city}";

			// Postal Code (tùy chọn)
			string postalSection = !string.IsNullOrEmpty(postalCode)
				? $"6104{postalCode}"
				: "";

			// Reference Transaction ID
			string refIdSection = !string.IsNullOrEmpty(transactionId)
				? $"62{(transactionId.Length):D2}{transactionId}"
				: "";

			// CRC (Checksum) – tạm bỏ qua ở đây (nếu bạn cần chính xác thì phải tính thuật toán CRC16)
			string crc = "63041234"; // Thay bằng giá trị thật nếu cần

			return payload + networkSpecific + merchantInfo + amountSection +
				   countrySection + nameSection + citySection + postalSection +
				   refIdSection + crc;
		}

		private static int GetCurrencyCode(string currency)
		{
			return currency.ToUpper() switch
			{
				"VND" => 704,
				"USD" => 840,
				"EUR" => 978,
				_ => 704
			};
		}
	}
}
