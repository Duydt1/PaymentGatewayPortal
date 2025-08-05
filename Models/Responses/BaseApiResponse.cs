using PaymentGatewayPortal.Commons;

namespace PaymentGatewayPortal.Models.Responses
{
    public class BaseApiResponse<T>
    {
        public string Status { get; set; } = ApiStatus.Success.ToString();
		public string Message { get; set; } = "Thành công";
        public int TotalItems { set; get; } = 0;
        public bool IsSuccess { set; get; } = false;
		public T Data { get; set; }
    }
}
