using PaymentGatewayPortal.Commons;

namespace PaymentGatewayPortal.Models.Requests
{
	public class SettingRequest : BaseRequest
	{
		public string? Group { get; set; } // Nhóm cấu hình: "SMS", "Payment", "System", "QRCode", ...
		public string? Key { get; set; }   // Tên key: "AmountStartKeyword", "OrderIdPrefix", ...
		public string? Value { get; set; } // Giá trị tương ứng
		public string? Description { get; set; } // Mô tả (tùy chọn)
		public bool IsActive { get; set; } = true;
	}
}
