namespace PaymentGatewayPortal.Commons
{
	public enum ApiStatus
	{
		Success = 200,           // Thành công
		NotFound = 404,        // Không tìm thấy
		Unauthorized = 401,    // Không có quyền truy cập
		Forbidden = 403,       // Bị cấm
		BadRequest = 400,      // Yêu cầu không hợp lệ
		Conflict = 409,        // Trạng thái xung đột
		Error = 500, // Lỗi server
		Created = 201,         // Tạo mới thành công
		NoContent = 204        // Không có nội dung trả về
	}

	public enum PaymentType
	{
		Terminal = 0,
		Merchant = 1,
	}

	/// <summary>
	/// Offline - Cho các điểm offline; 
	/// Product - Cho sản phẩm có mệnh giá cố định; 
	/// Online - Cho đơn hàng trên online; 
	/// /// </summary>
	public enum QrCodeType
    {
        Offline = 1, 
        Product = 3,// Product - Cho sản phẩm có mệnh giá cố định
        Online = 4,
    }

    public enum PartnerType
    {
        VNPayQr = 1,
        VietQR = 2,
        UnionPayQR = 3,
        SEAQR = 4,
        ALLQR = 5,
    }
    /// <summary>
    /// Đối với QR code loại 1 có phương thức khởi tạo là tĩnh; 
    /// Đối với kiểu QR code loại 3  có phương thức khởi tạo loại tĩnh; 
    /// Đối với kiểu QR code loại 4 chỉ có phương thức khởi tạo là động; 
    /// </summary>
    public enum InitMethod
    {
        Tinh = 11,
        Dong = 12,
    }

	public enum MethodGetQrCode
	{
		AST = 1,
		MB = 2,
	}

	public enum OrderStatus
    {
        New,
        Paid,
        Canceled,
		Overpaid,
		Underpaid,
	}

	public enum SettingGroup
	{
		System,
		Sms,
		Payment,
		QrCode,
		Email,
		Notification,
		Merchant,
		Bank
	}

	public enum SettingKey
	{
		/// <summary>
		/// Nhóm SMS
		/// </summary>
		/// 
		//Tiền 
		AmountStartKeyword,
		AmountEndKeyword,

		OrderIdStartKeyword,
		OrderIdEndKeyword,

		//Tên người gửi
		TransferNameStartKeyword,
		TransferNameEndKeyword,

		//Ngân hàng gửi
		TransferBankStartKeyword,
		TransferBankEndKeyword,

		//MessBody
		TranferStartContent,

		/// <summary>
		/// Nhóm Payment
		/// </summary>
		GatewayUrl,
		DefaultCurrency,
		SecretKey,

		/// <summary>
		/// Nhóm Bank
		/// </summary>
		DefaultBankAccount,
		FeePercentage,

		/// <summary>
		/// Nhóm Email
		/// </summary>
		SmtpHost,
		SmtpPort,
		SmtpUsername,
		SmtpPassword,
		
		/// Nhóm QR Code
		QrContentPrefix,
		QrDefaultSize,

		/// <summary>
		/// Nhóm Notification
		/// </summary>
		NotifyEmailEnabled,
		NotifySmsEnabled,

		
	}
}
