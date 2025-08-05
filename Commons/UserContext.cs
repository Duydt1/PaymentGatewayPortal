using System.Security.Claims;

namespace PaymentGatewayPortal.Commons
{
	public class UserContext
	{
		private readonly IHttpContextAccessor _httpContextAccessor;

		public UserContext(IHttpContextAccessor httpContextAccessor)
		{
			_httpContextAccessor = httpContextAccessor;
		}

		public Guid? UserId
		{
			get
			{
				var httpContext = _httpContextAccessor.HttpContext;
				if (httpContext == null) return null;

				var userIdClaim = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
				return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
			}
		}
		public Guid? MerchantId
		{
			get
			{
				var httpContext = _httpContextAccessor.HttpContext;
				if (httpContext == null) return null;

				var merchantIdClaim = httpContext.User.FindFirstValue(ClaimTypes.Sid);
				return Guid.TryParse(_httpContextAccessor.HttpContext?.User?.Claims.FirstOrDefault(c => c.Type == "sid")?.Value, out var guid)? guid: null;
			}
		}
		public string? UserName => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name);
		public string? Email => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);

		public bool IsAdmin
		{
			get
			{
				var httpContext = _httpContextAccessor.HttpContext;
				if (httpContext == null) return false;

				var role = httpContext.User.FindFirstValue(ClaimTypes.Role);
				if (role == "Admin") return true;

				return false;
			}
		}
	}
}
