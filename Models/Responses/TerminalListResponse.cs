using PaymentGatewayPortal.Datas.Entities;

namespace PaymentGatewayPortal.Models.Responses
{
    public class TerminalListResponse : BaseReponse
    {
        public TerminalData? Data { get; set; }
    }

    public class TerminalData
    {
        public List<Terminal> Terminals { get; set; }
        public Pagination? Pagination { get; set; }
    }
}
