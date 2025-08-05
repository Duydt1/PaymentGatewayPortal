using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Responses;
using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Models.Requests
{
    public class SyncTerminalRequest
    {
        [Required]
        public string MerchantShortName { set; get; } 
        [Required]
        public List<TerminalRequestData> Terminals { get; set; }

    }
    public class TerminalRequestData
    {
        public string? TerminalId { get; set; } // ID của terminal

        [Required]
        [StringLength(70)]
        [RegularExpression(@"^[a-zA-Z0-9\s]*$", ErrorMessage = "Terminal name can only contain letters, numbers, and spaces.")]
        public string TerminalName { get; set; } // Tên terminal

        [StringLength(150)]
        public string TerminalAddress { get; set; } // Địa chỉ kinh doanh của terminal

        [Required]
        [StringLength(20)]
        [RegularExpression(@"^[^\s]*$", ErrorMessage = "Bank account number cannot contain spaces or special characters.")]
        public string BankAccountNumber { get; set; } // Số tài khoản

        [Required]
        [StringLength(200)]
        public string BankAccountName { get; set; } // Chủ tài khoản

        [Range(0, 1, ErrorMessage = "Status must be either 0 (inactive) or 1 (active).")]
        public int Status { get; set; } // Trạng thái Terminal
    }
}
