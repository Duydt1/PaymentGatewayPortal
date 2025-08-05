//using Microsoft.AspNetCore.Mvc;
//using PaymentGatewayPortal.Commons;
//using PaymentGatewayPortal.Datas.Entities;
//using PaymentGatewayPortal.Models.Requests;
//using PaymentGatewayPortal.Models.Responses;
//using PaymentGatewayPortal.Services;
//using System.Text;

//namespace PaymentGatewayPortal.Controllers
//{
//	[ApiController]
//    [Route("api/[controller]")]
//    public class MBQRController(IServiceProvider serviceProvider) : ControllerBase
//    {
//        private readonly IServiceProvider _serviceProvider = serviceProvider;

//        [HttpGet("GetMerchants")]
//        public async Task<IActionResult> GetMerchants()
//        {
//            var mbService = _serviceProvider.GetService<IMBApiService>();
//            var merchants = await mbService.ListMidAsync(1,10, null);
//            return Ok(merchants);
//        }

//        [HttpGet("GetTerminals")]
//        public async Task<IActionResult> GetTerminals()
//        {
//            var mbService = _serviceProvider.GetService<IMBApiService>();
//            var merchants = await mbService.ListTidAsync(1, 10, null);
//            return Ok(merchants);
//        }

//        [HttpPost("AddMerchantSecretKey")]
//        public async Task<IActionResult> AddMerchantSecretKey(AddMechantSecretKey request)
//        {
//            var mbService = _serviceProvider.GetService<IMBApiService>();
//            await mbService.AddMerchantSecretKey(request);
//            return Ok();
//        }

//        [HttpPost("SyncMerchants")]
//        public async Task<IActionResult> SyncMerchants([FromBody] SyncMerchantRequest request)
//        {
//            var mbService = _serviceProvider.GetService<IMBApiService>();
//            var result = await mbService.SyncMerchantsAsync(request.Merchants);
//            return Ok(result);
//        }

//        [HttpPost("SyncTerminals")]
//        public async Task<IActionResult> SyncTerminals([FromBody] SyncTerminalRequest request)
//        {
//            var mbService = _serviceProvider.GetService<IMBApiService>();
//            var result = await mbService.SyncTerminalsAsync(request);
//            return Ok(result);
//        }

//        [HttpPost("GenerateQrCode")]
//        public async Task<IActionResult> SyncTerminals([FromBody] GenerateQrCodeRequest request)
//        {
//            var mbService = _serviceProvider.GetService<IMBApiService>();
//            var result = await mbService.GenerateQrCodeAsync(request);
//            return Ok(result);
//        }

//        [HttpPost("OrderUpdate")]
//        public async Task<ActionResult<BaseApiResponse<string>>> OrderUpdateAsync([FromBody] MerchantOURequest request)
//        {
//            var result = new BaseApiResponse<string>();
//            if (request == null)
//            {
//                result.Status = ApiStatus.Error.ToString();
//                result.Message = "Invalid transaction data";
//				return result;
//            }

//			var mbService = _serviceProvider.GetService<IMBApiService>();
//			result = await mbService.MerchantOrderUpdate(request);
//            return result;
//        }
//    }
//}
