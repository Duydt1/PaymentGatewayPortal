namespace PaymentGatewayPortal.Models.Responses
{
    public class CheckOrderResponse : BaseReponse
    {
        public CheckOrderResponseModel Data { get; set; }
    }

    public class CheckOrderResponseModel
    {
        public string TraceTransfer { get; set; } // Số trace của đối tượng giao dịch truy vấn
        public string StoreLabel { get; set; } // Tên Terminal, Tên cửa hàng
        public string TerminalLabel { get; set; } // Mã terminalID
        public string DebitAmount { get; set; } // Số tiền trước khuyến mại nếu giao dịch đó được khuyến mại
        public string RealAmount { get; set; } // Nếu giao dịch không hưởng khuyến mại = debitAmount; Với những giao dịch được khuyến mại sẽ = debitAmount – Số tiền được hưởng khuyến mại
        public string PayDate { get; set; } // Ngày giờ giao dịch, format yyyyMMddHHmmss
        public string RespCode { get; set; } // respCode của bản tin order update MB gửi cho merchant
        public string RespDesc { get; set; } // Mô tả mã lỗi của bản tin order update MB gửi cho merchant
        public string CheckSum { get; set; } // MD5(traceTransfer + payDate + debitAmount + accessKey)
        public string Rate { get; set; } // Tỷ giá ngoại, ví dụ: 1 USD = 23.000 VND, giá trị mặc định trống
        public string FtCode { get; set; } // Mã FT khi giao dịch thành công, bắt buộc khi respCode = 00
    }
}
