using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Responses;
using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Models.Requests
{
    public class SyncMerchantRequest
    {
        public List<MerchantRequestData> Merchants { get; set; }

    }
    public class MerchantRequestData
    {
        [Required]
        [StringLength(200)]
        public string MerchantName { get; set; } // Tên doanh nghiệp

        [Required]
        [StringLength(8, MinimumLength = 3)]
        [RegularExpression(@"^[a-zA-Z0-9\s]*$", ErrorMessage = "Short merchant name can only contain letters, numbers, and spaces.")]
        public string ShortMerchantName { get; set; } // Tên viết tắt

        [Required]
        [StringLength(150)]
        public string MerchantAddress { get; set; } // Địa chỉ đăng ký kinh doanh

        [Required]
        [MaxLength(13)]
        public string MerchantIdentity { get; set; } // Mã số thuế/CMND

        [Required]
        public int PaymentType { get; set; } // Loại thanh toán


        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[\p{L}\s]*$", ErrorMessage = "Contact name can only contain letters and spaces.")]
        public string ContactName { get; set; } // Tên người đại diện

        [Required]
        [StringLength(200)]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string ContactEmail { get; set; } // Email liên hệ

        [Required]
        [StringLength(13)]
        [RegularExpression(@"^\d{10,13}$", ErrorMessage = "Contact phone must be a number without country code.")]
        public string ContactPhone { get; set; } // Số điện thoại
        [StringLength(20)]
        [RegularExpression(@"^[^\s]*$", ErrorMessage = "Bank account number cannot contain spaces or special characters.")]
        public string BankAccountNumber { get; set; } // Số tài khoản

        [StringLength(200)]
        [RegularExpression(@"^[\p{L}\s]*$", ErrorMessage = "Bank account name can only contain letters and spaces.")]
        public string BankAccountName { get; set; } // Chủ tài khoản

        public int PartnerType { get; set; }
        public int Status { get; set; }
    }
}
