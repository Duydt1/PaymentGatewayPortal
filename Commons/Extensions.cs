namespace PaymentGatewayPortal.Commons
{
	public static class EnumExtensions
	{
		/// <summary>
		/// Chuyển enum thành chuỗi (string)
		/// </summary>
		public static string ToValueString<TEnum>(this TEnum enumValue) where TEnum : struct, Enum
		{
			return enumValue.ToString();
		}

		/// <summary>
		/// Lấy tất cả tên (name) của enum
		/// </summary>
		public static IEnumerable<string> GetAllNames<TEnum>() where TEnum : struct, Enum
		{
			return Enum.GetNames(typeof(TEnum));
		}

		/// <summary>
		/// Lấy tất cả giá trị (values) của enum dưới dạng danh sách
		/// </summary>
		public static IEnumerable<TEnum> GetValues<TEnum>() where TEnum : struct, Enum
		{
			return Enum.GetValues(typeof(TEnum)).Cast<TEnum>();
		}

		/// <summary>
		/// Kiểm tra một string có nằm trong enum không
		/// </summary>
		public static bool IsDefined<TEnum>(this string value) where TEnum : struct, Enum
		{
			return Enum.TryParse(value, true, out TEnum result);
		}

		/// <summary>
		/// Chuyển từ string sang enum (an toàn)
		/// </summary>
		public static TEnum ToEnum<TEnum>(this string value) where TEnum : struct, Enum
		{
			if (Enum.TryParse(value, true, out TEnum result))
			{
				return result;
			}
			throw new ArgumentException($"Invalid value '{value}' for enum type {typeof(TEnum)}");
		}
	}

	public static class SettingExtensions
	{
		public static string ExtractValue(string content, string startKeyword, string endKeyword, string contextKeyword = null)
		{
			if (string.IsNullOrEmpty(content)) return string.Empty;
			if (string.IsNullOrEmpty(startKeyword) || string.IsNullOrEmpty(endKeyword)) return string.Empty;

			int startIndex;

			// Bước 1: Nếu có contextKeyword, tìm startKeyword trong vùng đó
			if (!string.IsNullOrEmpty(contextKeyword))
			{
				int contextIndex = content.IndexOf(contextKeyword, StringComparison.Ordinal);
				if (contextIndex < 0) return string.Empty;

				startIndex = content.IndexOf(startKeyword, contextIndex + contextKeyword.Length, StringComparison.Ordinal);
			}
			else
			{
				startIndex = content.IndexOf(startKeyword, StringComparison.Ordinal);
			}

			if (startIndex < 0) return string.Empty;

			startIndex += startKeyword.Length;

			// Bước 2: Tìm endKeyword **gần nhất** kể từ startIndex
			int endIndex = content.IndexOf(endKeyword, startIndex, StringComparison.Ordinal);
			if (endIndex < 0) return string.Empty;

			// Trích xuất giá trị giữa startKeyword và endKeyword gần nhất
			return content.Substring(startIndex, endIndex - startIndex).Trim();
		}
	}
}
