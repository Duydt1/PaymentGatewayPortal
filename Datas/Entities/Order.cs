using PaymentGatewayPortal.Commons;
using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Datas.Entities
{
    public class Order : BaseEntity
    {
        [StringLength(8)]
        public string Code { get; set; }

        [Range(0, 1)]
        public int? Status { get; set; }

		public string StatusStr => Status.HasValue ? ((OrderStatus)Status.Value).ToString() : "Unknown";

		public Guid? TerminalId { get; set; }

        public decimal? TransactionAmount { get; set; }

        public decimal? DiscountAmount { get; set; }
		public decimal? RemainingAmount { get; set; }
		public string? DetailPayment { get; set; }

        [StringLength(32)]
        public string? BillNumber { get; set; }

        [StringLength(32)]
        public string? ReferenceLabelCode { get; set; }

        [StringLength(25)]
        public string? TransactionPurpose { get; set; }
        public Guid? MerchantId { get; set; }
        public string? FtCode { get; set; } 
        public string? QrCode { get; set; }
		[StringLength(300)]
		public string? Note {  get; set; }
	}
}
