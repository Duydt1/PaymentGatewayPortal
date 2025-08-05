using System.Security.Cryptography;
using System.Text;

namespace PaymentGatewayPortal.Commons
{
    public class Utility
    {
		public static string ComputeMd5(string input)
		{
			using var md5 = MD5.Create();
			var inputBytes = Encoding.UTF8.GetBytes(input);
			var hashBytes = md5.ComputeHash(inputBytes);
			return BitConverter.ToString(hashBytes).Replace("-", string.Empty).ToLower();
		}
    }
}
