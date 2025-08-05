using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Datas.Entities
{
    public class Terminal : BaseEntity
    {
        [StringLength(15)]
        public string? Code { get; set; } // ID của terminal

        [Required]
        [StringLength(70)]
        [RegularExpression(@"^[a-zA-Z0-9\s]*$", ErrorMessage = "Terminal name can only contain letters, numbers, and spaces.")]
        public string Name { get; set; } // Tên terminal

        [StringLength(150)]
        public string Address { get; set; } // Địa chỉ kinh doanh của terminal

        public Guid? BankId {  get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression(@"^[^\s]*$", ErrorMessage = "Bank account number cannot contain spaces or special characters.")]
        public string BankAccountNumber { get; set; } // Số tài khoản

        [Required]
        [StringLength(200)]
        public string BankAccountName { get; set; } // Chủ tài khoản

        public bool? Status { get; set; } // Trạng thái Terminal

        public Guid MerchantId { get; set; }

        public bool? IsDefault { get; set; }

        public bool? IsBankConnected { get; set; }

    }
}
