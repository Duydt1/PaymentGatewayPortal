using PaymentGatewayPortal.Datas.Entities;

namespace PaymentGatewayPortal.Models.Responses
{
    public class MerchantListResponse : BaseReponse
    {
        public MerchantResponseData? Data { get; set; }
    }

    public class MerchantResponseData
    {
        public List<Merchant>? Merchants { get; set; }
        public Pagination? Pagination { get; set; }
    }
   
}
