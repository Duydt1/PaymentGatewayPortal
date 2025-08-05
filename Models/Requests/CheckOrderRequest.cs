namespace PaymentGatewayPortal.Models.Requests
{
    public class CheckOrderRequest
    {
        public string? TerminalCode { get; set; }
        public string? TraceTransfer { get; set; } // Số FTCode của hệ thống MB gửi cho đối tác qua API Merchant Order Update khi giao dịch thành công
        public string? BillNumber { get; set; } // Nếu muốn check theo số biên lai với Qrcode Type 1 - động
        public string? ReferenceLabel { get; set; } // Mã đơn hàng merchant gửi cho MB khi tạo QR Code loại 4
        public string? CheckSum { get; set; } // MD5(traceTransfer + billNumber + referenceLabel + MerchantShortName + accessKey)
    }
}
