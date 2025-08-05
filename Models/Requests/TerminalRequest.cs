using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Models.Requests
{
    public class TerminalRequest : BaseRequest
    {
        public string? Address { get; set; } // Địa chỉ kinh doanh của terminal

        public int? MccCode { get; set; } // Mã MCC
        public string? MccName { get; set; }

        public string? BankId { get; set; }

        public string? BankAccountNumber { get; set; } // Số tài khoản

        public string? BankAccountName { get; set; } // Chủ tài khoản

        public bool? Status { get; set; }

        public string? MerchantId { get; set; }

        public bool? IsDefault { get; set; }
    }
}
