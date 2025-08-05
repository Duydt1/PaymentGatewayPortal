using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Datas.Entities
{
    public class Merchant : BaseEntity
    {
        [StringLength(200)]
        public string? Name { get; set; } // Tên doanh nghiệp

        [StringLength(8, MinimumLength = 3)]
        [RegularExpression(@"^[a-zA-Z0-9\s]*$", ErrorMessage = "Short merchant name can only contain letters, numbers, and spaces.")]
        public string? ShortName { get; set; } // Tên viết tắt

        [StringLength(150)]
        public string? Address { get; set; } // Địa chỉ đăng ký kinh doanh

        [MaxLength(13)]
        public string? Identity { get; set; } // Mã số thuế/CMND

        public int? PaymentType { get; set; } // Loại thanh toán

        [StringLength(50)]
        [RegularExpression(@"^[\p{L}\s]*$", ErrorMessage = "Contact name can only contain letters and spaces.")]
        public string? ContactName { get; set; } // Tên người đại diện

        [StringLength(200)]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? ContactEmail { get; set; } // Email liên hệ

        [StringLength(13)]
        [RegularExpression(@"^\d{10,13}$", ErrorMessage = "Contact phone must be a number without country code.")]
        public string? ContactPhone { get; set; } // Số điện thoại

        public string? Username { get; set; }
        public string? SecretKey { get; set; }
        public string? Password { get; set; }
        public bool? Status { get; set; }
        public string? WebhookUrl { get; set; }  
        public Guid? TemplateId { get; set; }
    }
}
