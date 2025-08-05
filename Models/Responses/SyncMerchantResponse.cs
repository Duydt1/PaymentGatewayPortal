namespace PaymentGatewayPortal.Models.Responses
{
    public class SyncMerchantResponse : BaseReponse
    {
        public string Error { get; set; }
        public string SoaErrorCode { get; set; }
        public string SoaErrorDesc { get; set; }
        public DataMerchantResponse Data { get; set; }
    }
    public class DataMerchantResponse
    {
        public List<SyncMerchantModel> Merchants { get; set; }
    }

    public class SyncMerchantModel
    {
        public int Seq { get; set; }
        public string MerchantName { get; set; }
        public string ShortMerchantName { get; set; }
        public string SyncStatus { get; set; }
        public string SyncError { get; set; }
        public string Message { get; set; }
    }
}
