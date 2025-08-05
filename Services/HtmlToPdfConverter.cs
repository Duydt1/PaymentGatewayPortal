using DinkToPdf;
using DinkToPdf.Contracts;

namespace PaymentGatewayPortal.Services
{
	public static class HtmlToPdfConverter
	{
		private static readonly IConverter _converter = new SynchronizedConverter(new PdfTools());

		public static byte[] Convert(string html)
		{
			var doc = new HtmlToPdfDocument
			{
				GlobalSettings = new GlobalSettings
				{
					ColorMode = ColorMode.Color,
					Orientation = Orientation.Portrait,
					PaperSize = PaperKind.A4,
					Margins = new MarginSettings { Top = 10, Bottom = 10 }
				},
				Objects =
			{
				new ObjectSettings
				{
					HtmlContent = html,
					WebSettings = { DefaultEncoding = "utf-8" }
				}
			}
			};

			return _converter.Convert(doc);
		}
	}
}
