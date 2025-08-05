namespace PaymentGatewayPortal.Datas.Entities
{
	public class TransactionLog : BaseEntity
    {
        public DateTime? SmsReceivedTime { get; set; }
        public string? SmsBody { get; set; }
		public string? TransferBank { get; set; }
		public string? TransferAccount { get; set; }
		public string? ReceiveAccount { get; set; }
		public string? ReceiveBank {  get; set; }
        public decimal? Amount { get; set; }
        public Guid? OrderId { get; set; }
        public string? Note {  get; set; }
        public DateTime? TransferTime { get; set; }
        public Guid? PayAccountId { get; set; }
        public Guid? MerchantId { get; set; }
    }
}
