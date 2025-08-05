namespace PaymentGatewayPortal.Models.Requests
{
    public class MerchantOURequest
    {
        public string? TraceTransfer { get; set; }
        public string? FtCode { get; set; }
        public string? StoreLabel { get; set; }
        public string? TerminalLabel { get; set; }
        public string? DebitAmount { get; set; }
        public string? RealAmount { get; set; }
        public string? PayDate { get; set; }
        public string? RespCode { get; set; }
        public string? RespDesc { get; set; }
        public string? CheckSum { get; set; }
        public string? Rate { get; set; }
        public string? BillNumber { get; set; }
        public string? ConsumerLabelTerm { get; set; }
        public string ReferenceLabelCode { get; set; }
        public string? UserName { get; set; }
        public string? EndPointUrl { get; set; }
        public List<MerchantOUAdditionalData>? AdditionalData { get; set; }

        public class MerchantOUAdditionalData
        {
            public string? Value { get; set; }
            public string? Name { get; set; }
        }
    }
}
