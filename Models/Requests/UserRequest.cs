using System.ComponentModel.DataAnnotations;

namespace PaymentGatewayPortal.Models.Requests
{
	public class UserRequest
	{
		[EmailAddress]
		public string Email { get; set; }
		public string? UserName { get; set; }
		public string Password { get; set; }
		public string? FullName { get; set; }
		public string? PhoneNumber { get; set; }
		public string? Address { get; set; }
		public string? Identity { get; set; }
		public string? RoleName { get; set; }
		public Guid? MerchantId { get; set; }
	}
}
