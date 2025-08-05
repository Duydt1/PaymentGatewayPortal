namespace PaymentGatewayPortal.Models.Requests
{
    public class UpdateQrCodeStatusRequest
	{
        public string? TraceTransfer { get; set; }
        public string? FtCode { get; set; }
        public long Amount { get; set; }
        public string? PayDate { get; set; }
        public string? CheckSum { get; set; } //checksum = traceTransfer + billNumber + payDate + DebitAmount + acccessKey
		public string? BillNumber { get; set; }
        public string? UserName { get; set; }
    }
}
