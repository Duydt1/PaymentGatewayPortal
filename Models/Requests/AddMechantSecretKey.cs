namespace PaymentGatewayPortal.Models.Requests
{
    public class AddMechantSecretKey
    {
        public string MerchantShortName { get; set; }
        public string SecretKey { get; set; }
    }
}
