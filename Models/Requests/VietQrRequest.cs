namespace PaymentGatewayPortal.Models.Requests
{
    public class VietQrRequest
    {
        public string accountName { get; set; }
        public string accountNo { get; set; }
        public string acqId { get; set; } // Mã ngân hàng
        public string amount { get; set; } // Số tiền (string)
        public string addInfo { get; set; } // Nội dung giao dịch
        public string format { get; set; } = "base64"; // Định dạng: base64, url, text
        public string template { get; set; } = "compact"; // compact, print, dynamic
        public bool qrOnly { get; set; } = false;
    }
}
