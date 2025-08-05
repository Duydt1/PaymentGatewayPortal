using Microsoft.AspNetCore.Identity;

namespace PaymentGatewayPortal.Datas.Entities
{
	public class AppUser : IdentityUser
	{
		public string? FullName { get; set; }
		public string? Address { get; set; }
		public string? Identity { get; set; }
		public Guid? MerchantId {  get; set; }

	}
}
