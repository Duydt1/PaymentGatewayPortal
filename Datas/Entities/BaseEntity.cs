using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Datas.Entities
{
	public class BaseEntity
	{
		[Key]
		public Guid Id { get; set; }
		public DateTime? CreatedDate { get; set; }
		public DateTime? UpdatedDate { get; set; }
		public Guid? OwnerId { get; set; }
	}
}
