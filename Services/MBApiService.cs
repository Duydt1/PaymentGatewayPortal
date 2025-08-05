using Microsoft.Extensions.Options;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PaymentGatewayPortal.Services
{
	public interface IMBApiService
    {
        Task<SyncMerchantResponse> SyncMerchantsAsync(List<MerchantRequestData> merchants);
        Task<SyncTerminalResponse> SyncTerminalsAsync(SyncTerminalRequest request);
        Task<List<Merchant>> ListMidAsync(int page, int size, string? keyword);
        Task<List<Terminal>> ListTidAsync(int page, int size, string? keyword);
        Task AddMerchantSecretKey(AddMechantSecretKey request);
        Task<GenerateQrCodeResponse> GenerateQrCodeAsync(GenerateQrCodeRequest request);
		//Task<BaseApiResponse<string>> MerchantOrderUpdate(MerchantOURequest request);
        Task<HttpResponseMessage> CallApi(string url, HttpMethod method, object requestBody = null, string? userName = null, string? secretKey = null);

	}
    public class MBApiService : IMBApiService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ApiSetting _apiSettings;
        private const string TokenCacheKey = "MBToken";
        private readonly string _userName = "pAHqVRCIxXOiAMzqg822SqvFK1er3pA2";
        private readonly string _password = "vjGA8EnI2G8VxwDj";
        private const string _userCreateMerchant = "TRANANH";
        private readonly string _secretKeyCreateMerchant = "lPPQHPbDheFltaL87kmoAxB5jBxuPFub66gj8ZceGdo0DJoDisZ37IG7r1Y6wjbp";

        public MBApiService(IOptions<ApiSetting> apiSettings, IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _apiSettings = apiSettings.Value;
        }

        public async Task<List<Merchant>> ListMidAsync(int page, int size, string? keyword)
        {
            var result = new List<Merchant>();
            var queryParameters = new List<string>
            {
                $"page={page}",
                $"size={size}"
            };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                queryParameters.Add($"keyword={Uri.EscapeDataString(keyword)}");
            }

            var url = $"{_apiSettings.BaseUrl}{_apiSettings.ApiEndpoints.Merchants}?{string.Join("&", queryParameters)}";

            var response = await CallApi(url, HttpMethod.Get);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var merchantResponse = JsonSerializer.Deserialize<MerchantListResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (merchantResponse.Data != null)
                {
                    result = merchantResponse.Data.Merchants;
                }
                return result;
            }
            else
            {
                // Log error or handle as needed
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error: {response.StatusCode} - {errorContent}");
            }
        }

        public async Task<List<Terminal>> ListTidAsync(int page, int size, string? keyword)
        {
            var result = new List<Terminal>();
            var queryParameters = new List<string>
            {
                $"page={page}",
                $"size={size}"
            };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                queryParameters.Add($"keyword={Uri.EscapeDataString(keyword)}");
            }

            var url = $"{_apiSettings.BaseUrl}{_apiSettings.ApiEndpoints.Terminals}?{string.Join("&", queryParameters)}";


            var response = await CallApi(url, HttpMethod.Get);
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var terminalResponse = JsonSerializer.Deserialize<TerminalListResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (terminalResponse.Data != null)
                    result = terminalResponse.Data.Terminals;
                return result;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error: {response.StatusCode} - {errorContent}");
            }
        }

        public async Task AddMerchantSecretKey(AddMechantSecretKey request)
        {
            var repo = _serviceProvider.GetService<IMerchantRepository>();
            await repo.AddSecretKeyAsync(request.MerchantShortName, request.SecretKey);
        }

        public async Task<SyncMerchantResponse> SyncMerchantsAsync(List<MerchantRequestData> merchants)
        {
            var result = new SyncMerchantResponse();
            var accessToken = await GetAccessTokenAsync();
            var body = new
            {
                merchants = merchants.Select(m => new
                {
                    merchantName = m.MerchantName,
                    shortMerchantName = m.ShortMerchantName,
                    merchantAddress = m.MerchantAddress,
                    merchantIdentity = EncryptData.Encrypt(m.MerchantIdentity),
                    provinceCode = "1",
                    districtCode = "6",
                    wardsCode = "178",
                    paymentType = m.PaymentType,
                    fee = 0,
                    contactName = m.ContactName,
                    contactEmail = EncryptData.Encrypt(m.ContactEmail),
                    contactPhone = EncryptData.Encrypt(m.ContactPhone),
                    bankCode = "311",
                    bankName = "311 - TMCP Quan Doi",
                    bankBranchCode = "01311038",
                    bankBranchName = "NH TMCP QUAN DOI CN SGD 3",
                    bankAccountName = m.BankAccountName,
                    bankAccountNumber = EncryptData.Encrypt(m.BankAccountNumber),
                    bankCurrencyCode = "1",
                    bankCurrencyName = "VND",
                    partnerType = m.PartnerType,
                }).ToList()
            };

            try
            {
                var url = $"{_apiSettings.BaseUrl}{_apiSettings.ApiEndpoints.SyncMerchant}";
                var apiResponse = await CallApi(url, HttpMethod.Post, body);
                var responseContent = await apiResponse.Content.ReadAsStringAsync();
                result = JsonSerializer.Deserialize<SyncMerchantResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (apiResponse.IsSuccessStatusCode)
                {
                }
            }
            catch (Exception ex)
            {
                result.ErrorCode = ex.Message;
                return result;
            }

            return result;
        }

        public async Task<SyncTerminalResponse> SyncTerminalsAsync(SyncTerminalRequest request)
        {
            var result = new SyncTerminalResponse();
            var body = new
            {
                terminals = request.Terminals.Select(m => new
                {
                    terminalId = string.IsNullOrEmpty(m.TerminalId) ? null : m.TerminalId,
                    terminalName = m.TerminalName,
                    terminalAddress = m.TerminalAddress,
                    provinceCode = "1",
                    districtCode = "6",
                    wardsCode = "178",
                    mccCode = "1024",
                    fee = 0,
                    bankCode = "311",
                    bankCodeBranch = "01311038",
                    bankAccountName = m.BankAccountName,
                    bankAccountNumber = EncryptData.Encrypt(m.BankAccountNumber),
                    bankCurrencyCode = "1",
                }).ToList()
            };

            try
            {
                var merchantRepo = _serviceProvider.GetService<IMerchantRepository>();
                var merchant = await merchantRepo.GetByShortNameAsync(request.MerchantShortName);

                if (merchant == null)
                {
                    result.ErrorDesc = new List<string>
                    {
                        "Merchant is not found"
                    };
                    return result;
                }

                var url = $"{_apiSettings.BaseUrl}{_apiSettings.ApiEndpoints.SyncTerminalNonOTP}";
                var apiResponse = await CallApi(url, HttpMethod.Post, body, merchant.Username, merchant.SecretKey);
                var responseContent = await apiResponse.Content.ReadAsStringAsync();
                result = JsonSerializer.Deserialize<SyncTerminalResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
            }
            catch (Exception ex)
            {
                result.ErrorCode = ex.Message;
                return result;
            }

            return result;
        }

        public async Task<GenerateQrCodeResponse> GenerateQrCodeAsync(GenerateQrCodeRequest request)
        {
            var result = new GenerateQrCodeResponse();
            var body = new
            {
                terminalID = string.IsNullOrEmpty(request.TerminalCode) ? null : request.TerminalCode,
                qrcodeType = request.QrCodeType,
                initMethod = request.InitMethod,
                transactionAmount = request.TransactionAmount,
                referenceLabelCode = request.ReferenceLabelCode,
                transactionPurpose = request.TransactionPurpose,
                partnerType = request.PartnerType,
                billNumber = request.BillNumber,
            };

            try
            {
                var terminalRepo = _serviceProvider.GetService<ITerminalRepository>();
                var terminal = await terminalRepo.GetByTerminalCodeAsync(request.TerminalCode);

                if (terminal == null)
                {
                    result.ErrorDesc =
                    [
                        "Terminal is not found"
                    ];
                    return result;
                }

                var merchantRepo = _serviceProvider.GetService<IMerchantRepository>();
                var merchant = await merchantRepo.GetByIdAsync(terminal.MerchantId);

                if (merchant == null)
                {
                    result.ErrorDesc =
                    [
                        "Merchant is not found"
                    ];
                    return result;
                }

                var url = $"{_apiSettings.BaseUrl}{_apiSettings.ApiEndpoints.CreateQrCode}";
                var apiResponse = await CallApi(url, HttpMethod.Post, body, merchant.Username, merchant.SecretKey);
                var responseContent = await apiResponse.Content.ReadAsStringAsync();
                result = JsonSerializer.Deserialize<GenerateQrCodeResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (apiResponse.IsSuccessStatusCode)
                {
                    var repo = _serviceProvider.GetService<IOrderRepository>();
                    var dataResponse = result.Data;
                    await repo.CreateAsync(new Order
                    {
                        TerminalId = terminal.Id,
                        TransactionAmount = (int)request.TransactionAmount,
                        BillNumber = request.BillNumber,
                        ReferenceLabelCode = request.ReferenceLabelCode,
                        TransactionPurpose = request.TransactionPurpose,
                    });
                }
            }
            catch (Exception ex)
            {
                result.ErrorCode = ex.Message;
            }

            return result;
        }

        public async Task<CheckOrderResponse> CheckOrderAsync(CheckOrderRequest request)
        {
            var result = new CheckOrderResponse();
            var terminalRepo = _serviceProvider.GetService<ITerminalRepository>();
            var terminal = await terminalRepo.GetByTerminalCodeAsync(request.TerminalCode);

            if (terminal == null)
            {
                result.ErrorDesc = new List<string>
                    {
                        "Terminal is not found"
                    };
                return result;
            }

            var merchantRepo = _serviceProvider.GetService<IMerchantRepository>();
            var merchant = await merchantRepo.GetByIdAsync(terminal.MerchantId);

            if (merchant == null)
            {
                result.ErrorDesc = new List<string>
                    {
                        "Merchant is not found"
                    };
                return result;
            }
            var checkSum = $"{request.TraceTransfer}{request.BillNumber}{request.ReferenceLabel}";
            var md5CheckSum = Utility.ComputeMd5(checkSum);
            var body = new
            {
                terminalID = string.IsNullOrEmpty(request.TerminalCode) ? null : request.TerminalCode,
                //qrcodeType = request.QrCodeType,
                //initMethod = request.InitMethod,
                //transactionAmount = request.TransactionAmount,
                //referenceLabelCode = request.ReferenceLabelCode,
                //transactionPurpose = request.TransactionPurpose,
                //partnerType = request.PartnerType,
                billNumber = request.BillNumber,
            };

            try
            {
                

                var url = $"{_apiSettings.BaseUrl}{_apiSettings.ApiEndpoints.CreateQrCode}";
                var apiResponse = await CallApi(url, HttpMethod.Post, body, merchant.Username, merchant.SecretKey);
                var responseContent = await apiResponse.Content.ReadAsStringAsync();
                result = JsonSerializer.Deserialize<CheckOrderResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (apiResponse.IsSuccessStatusCode)
                {
                    var repo = _serviceProvider.GetService<IOrderRepository>();
                    var dataResponse = result.Data;
                    await repo.CreateAsync(new Order
                    {
                        //TerminalCode = terminal.Code,
                        //QrCodeType = (int)request.QrCodeType,
                        //PartnerType = (int)request.PartnerType,
                        //InitMethod = (int)request.InitMethod,
                        //TransactionAmount = (int)request.TransactionAmount,
                        //BillNumber = request.BillNumber,
                        //ReferenceLabelCode = request.ReferenceLabelCode,
                        //TransactionPurpose = request.TransactionPurpose,
                    });
                }
            }
            catch (Exception ex)
            {
                result.ErrorCode = ex.Message;
            }

            return result;
        }

        public async Task<HttpResponseMessage> CallApi(string url, HttpMethod method, object requestBody = null, string? userName = null, string? secretKey = null)
        {
            var accessToken = await GetAccessTokenAsync();
            if (string.IsNullOrEmpty(accessToken))
            {
                throw new Exception("Unable to retrieve access token");
            }
            var httpClientFactory = _serviceProvider.GetService<IHttpClientFactory>();
            var client = httpClientFactory.CreateClient();

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            client.DefaultRequestHeaders.Add("username", string.IsNullOrEmpty(userName) ? _userCreateMerchant : userName);
            client.DefaultRequestHeaders.Add("ClientMessageId", Guid.NewGuid().ToString());
            client.DefaultRequestHeaders.Add("secretKey", string.IsNullOrEmpty(secretKey) ? _secretKeyCreateMerchant : secretKey);

            var request = new HttpRequestMessage(method, url);

            if (method == HttpMethod.Post && requestBody != null)
            {
                var jsonBody = JsonSerializer.Serialize(requestBody);
                request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            }
            return await client.SendAsync(request);
        }

		private async Task<string> GetAccessTokenAsync()
        {
            var cacheService = _serviceProvider.GetService<IRedisCacheService>();
            var token = await cacheService.GetCacheAsync<TokenResponse>(TokenCacheKey);
            if (token != null)
            {
                var timeRemaining = token.ExpiresDate - DateTime.Now;
                if (timeRemaining > TimeSpan.FromMinutes(1))
                    return token.Access_Token;
            }
            else
            {
                token = await RequestNewTokenAsync();
                if (token != null)
                {
                    var expirationTime = TimeSpan.FromSeconds(token.Expires_In - 60);
                    token.ExpiresDate = DateTime.Now.AddSeconds(token.Expires_In);

                    cacheService.SetCacheAsync(TokenCacheKey, token, expirationTime);
                }
            }
            return token.Access_Token;
        }

        private async Task<TokenResponse?> RequestNewTokenAsync()
        {
            var httpClientFactory = _serviceProvider.GetService<IHttpClientFactory>();
            var client = httpClientFactory.CreateClient();

            var authHeaderValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_userName}:{_password}"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authHeaderValue);

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "client_credentials")
            });
            var tokenUrl = _apiSettings.BaseUrl + _apiSettings.ApiEndpoints.Token;
            var response = await client.PostAsync(tokenUrl, content);
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<TokenResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }

            return null;
        }

  //      public async Task<BaseApiResponse<string>> MerchantOrderUpdate(MerchantOURequest request)
  //      {
  //          var result = new BaseApiResponse<string>();
  //          try
  //          {
		//		var cacheService = _serviceProvider.GetService<IRedisCacheService>();
		//		string? cacheKey = string.IsNullOrEmpty(request.BillNumber) ? request.ReferenceLabelCode : request.BillNumber;
		//		await cacheService.SetCacheAsync("BillNumber_" + cacheKey, request, TimeSpan.FromDays(1));
		//		var orderService = _serviceProvider.GetService<IOrderService>();
		//		var order = await orderService.UpdateFtCode(request.BillNumber, request.FtCode);
  //              result.Status = ApiStatus.Success.ToString();
		//	}
  //          catch (Exception ex)
  //          {
  //              result.Status = ApiStatus.Error.ToString();
  //              result.Message = ex.Message;
  //              return result;

		//	}
  //          return result;
		//}
	}
}
