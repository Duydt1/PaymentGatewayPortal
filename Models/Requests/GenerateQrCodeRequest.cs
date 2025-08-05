using PaymentGatewayPortal.Commons;

namespace PaymentGatewayPortal.Models.Requests
{
    public class GenerateQrCodeRequest
    {
        public string TerminalCode { get; set; }
        public QrCodeType QrCodeType { get; set; }
        public InitMethod InitMethod { get; set; }
        public int TransactionAmount { get; set; }
        public string? BillNumber { get; set; }
        public string? TransactionPurpose { get; set; }
        public PartnerType PartnerType { get; set; }
        public string? ReferenceLabelCode { get; set; }
    }
}
