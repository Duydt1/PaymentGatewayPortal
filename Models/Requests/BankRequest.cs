namespace PaymentGatewayPortal.Models.Requests
{
    public class BankRequest : BaseRequest
    {
        public string? Bin { get; set; }
        public string? ShortName { get; set; }
        public string? Logo { get; set; }
        public bool? TransferSupported { get; set; }
        public bool? LookupSupported { get; set; }
        public string? SwiftCode { get; set; }
        public int? Support { get; set; }
        public bool? IsTransfer { get; set; }
    }
}
