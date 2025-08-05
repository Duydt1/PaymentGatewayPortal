namespace PaymentGatewayPortal.Models.Responses
{
    public class SyncTerminalResponse : BaseReponse
    {
        public DataTerminalResponse Data { get; set; }
    }
    public class DataTerminalResponse
    {
        public List<SyncTerminalModel> Result { get; set; }
    }

    public class SyncTerminalModel
    {
        public int Seq { get; set; }
        public string TerminalName { get; set; }
        public string TerminalId { get; set; }
        public string SyncStatus { get; set; }
        public string SyncError { get; set; }
        public string Message { get; set; }
    }
}
