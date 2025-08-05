namespace PaymentGatewayPortal.Models.Responses
{
    public class BaseReponse
    {
        public string ClientMessageId { get; set; }
        public string ErrorCode { get; set; }
        public List<string>? ErrorDesc { get; set; }
    }
}
