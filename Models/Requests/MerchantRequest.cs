namespace PaymentGatewayPortal.Models.Requests
{
	public class MerchantRequest : BaseRequest
    {
        public string? ShortName { get; set; } // Tên viết tắt

        public string? Address { get; set; } // Địa chỉ đăng ký kinh doanh

        public string? Identity { get; set; } // Mã số thuế/CMND

        public string? ContactName { get; set; } // Tên người đại diện

        public string? ContactEmail { get; set; } // Email liên hệ

        public string? ContactPhone { get; set; } // Số điện thoại

        public int? Status { get; set; }
        public string? Username { get; set; }
		public string? SecretKey { get; set; }
		public string? Password { get; set; }
        public string? WebhookUrl { get; set; }
		public string? TemplateId { get; set; }
		public int? MethodGetQrCode { get; set; }

        //thông tin ngân hàng
		public string? BankAccountNumber { get; set; }
		public string? BankAccountName { get; set; }
		public string? BankCode { get; set; }
	}
}
