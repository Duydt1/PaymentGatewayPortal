using PaymentGatewayPortal.Models.Requests;

namespace PaymentGatewayPortal.Models.Responses
{
    public class GenerateQrCodeResponse : BaseReponse
    {
        public CreateQrCodeResponse  Data { get; set; }
    }

    public class CreateQrCodeResponse
    {
        public string QrCode { get; set; }
        public string AccountQR { get; set; }
        public string ReferenceLabelCode { get; set; }
    }
}
