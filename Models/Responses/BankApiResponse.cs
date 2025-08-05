using PaymentGatewayPortal.Datas.Entities;

namespace PaymentGatewayPortal.Models.Responses
{
    public class BankApiResponse
    {
        public string Code { get; set; }
        public string Desc { get; set; }
        public List<BankResponseModel> Data { get; set; }

    }

    public class BankResponseModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Bin { get; set; }
        public string ShortName { get; set; }
        public string Logo { get; set; }
        public bool TransferSupported { get; set; }
        public bool LookupSupported { get; set; }
        public int Support { get; set; }
        public bool IsTransfer { get; set; }
        public string SwiftCode { get; set; }
    }
}
