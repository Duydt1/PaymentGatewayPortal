using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Datas.Entities
{
    public class PaymentAccount : BaseEntity
    {
		[StringLength(20)]
		public string? BankAccountNumber { get; set; } // Số tài khoản

		[StringLength(200)]
		public string? BankAccountName { get; set; } // Chủ tài khoản
		public Guid? BankId { get; set; }
		public bool? IsDefault { get; set; }
		public Guid? MerchantId { get; set; }
    }
}
