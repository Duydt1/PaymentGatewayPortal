using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using System.Text;
using System.Text.Json;

namespace PaymentGatewayPortal.Services
{
	public interface IOrderService : IBaseService<Order, OrderRequest>
	{
		Task<BaseApiResponse<QrCodeResponse>> GenerateQrCode(Guid id);

		Task<BaseApiResponse<string>> CheckQrCode(Guid id);

		Task<BaseApiResponse<string>> UpdateQrCodeStatus(UpdateQrCodeStatusRequest request);

		Task<Order> GetOrderByBillNumber(string billNumver);

		Task<BaseApiResponse<Order>> UpdateOrderStatus(Guid id, int orderStatus);
		Task<BaseApiResponse<IEnumerable<Order>>> GetAllUnpaidAsync(BaseFilterRequest filter);
		Task<BaseApiResponse<byte[]>> PrintOrderInvoice(Guid orderId);
	}
	public class OrderService(IServiceProvider serviceProvider, ILogger<BaseService<Order, OrderRequest>> logger) : BaseService<Order, OrderRequest>(serviceProvider, logger), IOrderService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly ILogger<BaseService<Order, OrderRequest>> _logger = logger;
	
		protected override Order ConvertRequestToEntity(OrderRequest request, Order? existingEntity = null)
		{
			existingEntity ??= new Order
			{
				Id = Guid.NewGuid()
			};
			existingEntity.Code = request.Code;
			existingEntity.Status = request.Status;
			existingEntity.TerminalId = !string.IsNullOrEmpty(request.TerminalId) ? Guid.Parse(request.TerminalId) : null;
			existingEntity.MerchantId = request.MerchantId;
			existingEntity.TransactionAmount = request.TransactionAmount;
			existingEntity.DiscountAmount = request.DiscountAmount;
			existingEntity.BillNumber = request.BillNumber;
			existingEntity.OwnerId = request.OwnerId;
			existingEntity.ReferenceLabelCode = request.ReferenceLabelCode;
			existingEntity.TransactionPurpose = request.TransactionPurpose;
			return existingEntity;
		}

		public async Task<Order> GetOrderByBillNumber(string billNumver)
		{
			var repoOrder = _serviceProvider.GetService<IOrderRepository>();
			return await repoOrder.GetOrderByBillNumberAsync(billNumver);
		}

		public virtual async Task<BaseApiResponse<IEnumerable<Order>>> GetAllAsync(BaseFilterRequest filter)
		{
			var repository = _serviceProvider.GetRequiredService<IOrderRepository>();
			var (items, totalItems) = await repository.GetListAsync(filter);

			return new BaseApiResponse<IEnumerable<Order>>
			{
				Status = ApiStatus.Success.ToString(),
				Data = items,
				IsSuccess = totalItems > 0,
				TotalItems = totalItems

			};
		}

		public async Task<BaseApiResponse<IEnumerable<Order>>> GetAllUnpaidAsync(BaseFilterRequest filter)
		{
			var repository = _serviceProvider.GetRequiredService<IOrderRepository>();
			var (items, totalItems) = await repository.GetListAsync(filter);

			return new BaseApiResponse<IEnumerable<Order>>
			{
				Status = ApiStatus.Success.ToString(),
				Data = items,
				IsSuccess = totalItems > 0,
				TotalItems = totalItems

			};
		}

		public async Task<Order> GetOrderByBillNumberAsync(string billNumber)
		{
			var repository = _serviceProvider.GetService<IOrderRepository>();
			return await repository.GetOrderByBillNumberAsync(billNumber);
		}

		public async Task<BaseApiResponse<QrCodeResponse>> GenerateQrCode(Guid id)
		{
			var result = new BaseApiResponse<QrCodeResponse>();
			var repository = _serviceProvider.GetService<IOrderRepository>();
			var order = await repository.GetByIdAsync(id);

			var repoMerchant = _serviceProvider.GetService<IMerchantRepository>();
			//var merchant = await repoMerchant.GetByIdAsync(order.MerchantId.Value);

			var paymentAccountService = _serviceProvider.GetService<IPaymentAccountService>();
			var paymentAccount = await paymentAccountService.GetDefaultAccountAsync(order.MerchantId.Value);

			if (!string.IsNullOrEmpty(order.QrCode))
			{
				result.Data = new QrCodeResponse
				{
					QrCode = order.QrCode,
					BankAccountName = paymentAccount != null ? paymentAccount.BankAccountName : string.Empty,
					BankAccountNumber = paymentAccount != null ? paymentAccount.BankAccountNumber : string.Empty,
					Amout = order.TransactionAmount.Value,
				};

				return result;
			}
			else
			{
				var repoBank = _serviceProvider.GetService<IBankRepository>();
				var bank = await repoBank.GetByIdAsync(paymentAccount.BankId ?? Guid.Empty);
				long amountData = decimal.ToInt64(order.TransactionAmount.Value);
				var qrCodeData = await GenerateVietQrAsync(new VietQrRequest
				{
					accountName = paymentAccount != null ? paymentAccount.BankAccountName : string.Empty,
					accountNo = paymentAccount != null ? paymentAccount.BankAccountNumber : string.Empty,
					acqId = bank.Bin,
					amount = amountData.ToString(),
					addInfo = order.BillNumber
				});

				if (qrCodeData.data == null)
				{
					result.IsSuccess = false;
					result.Status = ApiStatus.Error.ToString();
					result.Message = qrCodeData.desc;
					return result;
				}

				result.Data = new QrCodeResponse
				{
					QrCode = qrCodeData.data.qrCode,
					QrCodeDataUrl = qrCodeData.data.qrDataURL,
					BankAccountName = paymentAccount != null ? paymentAccount.BankAccountName : string.Empty,
					BankAccountNumber = paymentAccount != null ? paymentAccount.BankAccountNumber : string.Empty,
					Amout = order.TransactionAmount.Value,
				};
			}

			result.IsSuccess = true;
			result.Status = ApiStatus.Success.ToString();
			return result;
		}

		public async Task<BaseApiResponse<string>> CheckQrCode(Guid id)
		{
			var cacheService = _serviceProvider.GetService<IRedisCacheService>();
			var result = new BaseApiResponse<string>();
			var transactionLogService = _serviceProvider.GetService<ITransactionLogService>();
			//var transactionLog = transactionLogService.GetByOrderId(id);

			var repoOrder = _serviceProvider.GetService<IOrderRepository>();
			var order = await repoOrder.GetByIdAsync(id);
			if (order == null)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Order not found";
				return result;
			}

			var cacheKey = $"BillNumber_{order.BillNumber}";
			var transactionLog = await cacheService.GetCacheAsync<TransactionLog>(cacheKey);

			if (transactionLog == null)
			{
				transactionLog = await transactionLogService.GetByOrderId(id);
				if (transactionLog == null)
				{
					result.Status = ApiStatus.Error.ToString();
					result.Message = "Không tìm thấy thông tin thanh toán";
					return result;
				}
			}

			UpdateOrderStatus(order, transactionLog.Amount);

			await repoOrder.UpdateAsync(order);

			result.Data = order.Status.HasValue ? ((OrderStatus)order.Status.Value).ToString() : "Unknown";
			result.IsSuccess = true;
			result.Status = ApiStatus.Success.ToString();
			await cacheService.RemoveCacheAsync(cacheKey);
			return result;
		}

		public override async Task<BaseApiResponse<Order>> CreateAsync(OrderRequest request)
		{
			var result = new BaseApiResponse<Order>();
			try
			{
				if (request.Details.Count == 0)
				{
					result.Status = ApiStatus.Error.ToString();
					result.IsSuccess = false;
					result.Message = "Detail must have value";
					return result;
				}
				request.BillNumber = string.Empty;
				request.ReferenceLabelCode = string.Empty;

				var repoSetting = _serviceProvider.GetService<ISettingService>();
				var orderStartKeyWord = await repoSetting.GetSettingValueByKeyAsync(SettingKey.OrderIdStartKeyword.ToString());
				var orderEndKeyWord = await repoSetting.GetSettingValueByKeyAsync(SettingKey.OrderIdEndKeyword.ToString());

				if (request.MerchantId != null)
				{
					var repoMerchant = _serviceProvider.GetService<IMerchantRepository>();
					var merchant = await repoMerchant.GetByIdAsync(request.MerchantId.Value);
					if (merchant.Id != null)
					{
						var now = DateTime.Now;
						int tickLength = 8;

						var codeWithShortTicks = $"{orderStartKeyWord}{merchant.ShortName.ToUpper()}T{now.Month}{now.Year % 100}{now.Ticks.ToString().Substring(now.Ticks.ToString().Length - tickLength)}{orderEndKeyWord}";
						request.BillNumber = codeWithShortTicks;
						request.ReferenceLabelCode = codeWithShortTicks;
					}
				}

				var entity = ConvertRequestToEntity(request);
				var repository = _serviceProvider.GetService<IOrderRepository>();
				await repository.CreateAsync(entity);

				result.Status = ApiStatus.Success.ToString();
				result.IsSuccess = true;
				result.Data = entity;

				var detailService = _serviceProvider.GetService<IOrderDetailService>();
				foreach (var item in request.Details)
				{
					item.OrderId = entity.Id.ToString();
					await detailService.CreateAsync(item);
				}

			}
			catch (Exception ex)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = ex.Message;
			}
			return result;
		}
		private async Task<VietQrResponse> GenerateVietQrAsync(VietQrRequest request)
		{
			using var client = new HttpClient();
			var setting = _serviceProvider.GetService<IConfiguration>();
			client.DefaultRequestHeaders.Add("x-client-id", setting["VietQR:ClientID"]);

			client.DefaultRequestHeaders.Add("x-api-key", setting["VietQR:APIKey"]);

			var json = JsonSerializer.Serialize(request);
			var content = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await client.PostAsync("https://api.vietqr.io/v2/generate", content);
			var result = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
			{
				throw new Exception($"Không thể tạo QR - HTTP Status: {response.StatusCode}");
			}
			var responseData = JsonSerializer.Deserialize<VietQrResponse>(result);
			return responseData;
		}

		public override async Task<BaseApiResponse<Order>> UpdateAsync(Guid id, OrderRequest request)
		{
			var result = new BaseApiResponse<Order>();
			try
			{
				var repository = _serviceProvider.GetService<IBaseRepository<Order>>();
				// Fetch existing entity
				if (id == Guid.Empty)
				{
					result.Status = ApiStatus.NotFound.ToString();
					result.IsSuccess = false;
					result.Message = $"Order Id cannot be empty.";
					return result;
				}

				var existingEntity = await repository.GetByIdAsync(id);
				if (existingEntity == null)
				{
					result.Status = ApiStatus.NotFound.ToString();
					result.IsSuccess = false;
					result.Message = $"Order not found with ID: {id}";
					return result;
				}

				// Update fields from request
				var updatedEntity = ConvertRequestToEntity(request, existingEntity);
				await repository.UpdateAsync(updatedEntity);

				var detailService = _serviceProvider.GetService<IOrderDetailService>();

				var details = await detailService.GetListByOrderId(existingEntity.Id);
				var existingDetail = details.Data.ToDictionary(x => x.ProductCode, x => x);
				var updatedDetails = new List<OrderDetail>();
				var addDetails = new List<OrderDetailRequest>();
				foreach (var item in request.Details)
				{
					if (existingDetail.TryGetValue(item.ProductCode, out OrderDetail? value))
					{
						var detail = value;
						await detailService.UpdateAsync(detail.Id, item);
						existingDetail.Remove(item.ProductCode);
					}
					else
					{
						item.OrderId = updatedEntity.Id.ToString();
						addDetails.Add(item);
					}
				}
				// Remaining details in existingDetail should be deleted
				var toDelete = existingDetail.Values.Select(x => x.Id).ToList();

				// Update details in database
				await detailService.DeleteRangeAsync(toDelete);
				await detailService.CreateRangeAsync(addDetails);
				result.Status = ApiStatus.Success.ToString();
				result.IsSuccess = true;
				result.Data = updatedEntity;
			}
			catch (Exception ex)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = ex.Message;
			}
			return result;
		}

		public async Task<BaseApiResponse<string>> UpdateQrCodeStatus(UpdateQrCodeStatusRequest request)
		{
			var result = new BaseApiResponse<string>();
			var configuration = _serviceProvider.GetRequiredService<IConfiguration>();
			var accessKey = configuration["AccessKey"];

			var rawData = $"{request.TraceTransfer}{request.BillNumber}{request.PayDate}{request.Amount}{accessKey}";
			var calculatedCheckSum = CalculateMD5(rawData);

			if (!string.Equals(calculatedCheckSum, request.CheckSum, StringComparison.OrdinalIgnoreCase))
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Invalid CheckSum";
				return result;
			}

			var repoOrder = _serviceProvider.GetService<IOrderRepository>();
			var order = await repoOrder.GetOrderByBillNumberAsync(request.BillNumber);
			if (order == null)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = "Order not found";
				return result;
			}

			order.FtCode = request.FtCode;

			var paymentDetails = string.IsNullOrEmpty(order.DetailPayment)
								? new List<OrderPaymentDetail>()
								: JsonSerializer.Deserialize<List<OrderPaymentDetail>>(order.DetailPayment) ?? new List<OrderPaymentDetail>();

			paymentDetails.Add(new OrderPaymentDetail
			{
				Time = paymentDetails.Count + 1,
				Amount = request.Amount
			});
			var totalPaid = paymentDetails.Sum(x => x.Amount);
			order.RemainingAmount = order.TransactionAmount - totalPaid;


			var remainingAmount = order.TransactionAmount - request.Amount;
			UpdateOrderStatus(order, totalPaid);
			order.DetailPayment = JsonSerializer.Serialize(paymentDetails);
			await repoOrder.UpdateAsync(order);

			result.Data = order.Status.HasValue ? ((OrderStatus)order.Status.Value).ToString() : "Unknown";
			result.IsSuccess = true;
			result.Status = ApiStatus.Success.ToString();
			return result;
		}
		public async Task<BaseApiResponse<Order>> UpdateOrderStatus(Guid id, int orderStatus)
		{
			var result = new BaseApiResponse<Order>();
			try
			{
				var repoOrder = _serviceProvider.GetService<IOrderRepository>();
				var order = await repoOrder.GetByIdAsync(id);
				order.Status = orderStatus;
				result.Data = await repoOrder.UpdateAsync(order);
				result.Status = ApiStatus.Success.ToString();
				result.IsSuccess = true;
			}
			catch (Exception ex)
			{
				result.Status = ApiStatus.Error.ToString();
				result.Message = ex.Message;
			}

			return result;
		}

		public async Task<BaseApiResponse<byte[]>> PrintOrderInvoice(Guid orderId)
		{
			var result = new BaseApiResponse<byte[]>();
			var repoOrder = _serviceProvider.GetService<IOrderRepository>();
			var order = await repoOrder.GetByIdAsync(orderId);
			if (order == null)
			{
				_logger.LogWarning("Không tìm thấy thông tin đơn hàng");
				return result;
			};

			var pdfService = _serviceProvider.GetRequiredService<IPdfService>();
			result = await pdfService.GenerateInvoicePdfAsync(order);
			return result;
		}

		private string CalculateMD5(string input)
		{
			using var md5 = System.Security.Cryptography.MD5.Create();
			var inputBytes = Encoding.UTF8.GetBytes(input);
			var hashBytes = md5.ComputeHash(inputBytes);
			return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
		}

		private void UpdateOrderStatus(Order order, decimal? totalPaid)
		{
			if (totalPaid == null)
			{
				order.Status = (int?)OrderStatus.New;
			}
			else if (order.TransactionAmount == totalPaid)
			{
				order.Status = (int?)OrderStatus.Paid;
				order.QrCode = ""; // Xóa QR khi đủ tiền
			}
			else if (totalPaid > order.TransactionAmount)
			{
				order.Status = (int?)OrderStatus.Overpaid;
			}
			else
			{
				order.Status = (int?)OrderStatus.Underpaid;
			}
		}

	}
}
