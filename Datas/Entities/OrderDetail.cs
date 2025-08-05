using PaymentGatewayPortal.Datas.Entities;
using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Datas.Entities
{
    public class OrderDetail : BaseEntity
    {
        public Guid OrderId { get; set; }  
		public string ProductCode { get; set; }
		public string ProductName { get; set; }
		public string Unit { get; set; }
        public decimal? Price { get; set; }
		public decimal Quantity { get; set; }

        [Range(1, 9999999999999)]
        public decimal? Total {  get; set; }

        [Range(1, 9999999999999)]
        public decimal? DiscountAmount {  get; set; }

        [Range(1, 9999999999999)]
        public decimal? TotalAfterDiscount { get; set; }
    }
}
