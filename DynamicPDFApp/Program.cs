using ceTe.DynamicPDF;
using ceTe.DynamicPDF.PageElements;
using ceTe.DynamicPDF.PageElements.BarCoding;
using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Configuration.FileExtensions;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.Options;
using Path = System.IO.Path;
//using Microsoft.Extensions.Configuration.EnvironmentVariables;
//using Microsoft.Extensions.Configuration.CommandLine;
//using Microsoft.Extensions.Configuration.Abstractions;
//using Microsoft.Extensions.Configuration.Binder;
//using Microsoft.Extensions.Configuration.UserSecrets;
//using Microsoft.Extensions.Configuration.Xml;
//using Microsoft.Extensions.Configuration.Ini;
//using Microsoft.Extensions.Configuration.Memory;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.FileProviders;

namespace DynamicPDFApp
{
    internal class Program
    {
        static int Main(string[] args)
        {
            // Load configuration (works reliably for console apps)
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();

            string? licenseKey = config["DynamicPdf:LicenseKey"];

            if (string.IsNullOrWhiteSpace(licenseKey) || licenseKey.Contains("PUT-YOUR-LICENSE-KEY", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("DynamicPDF license key is missing. Set DynamicPdf:LicenseKey in appsettings.json.");
                return 1;
            }

            // ✅ Apply DynamicPDF license (returns true if valid)
            bool ok = Document.AddLicense(licenseKey); // official API :contentReference[oaicite:2]{index=2}
            if (!ok)
            {
                Console.WriteLine("DynamicPDF license key is not valid (Document.AddLicense returned false).");
                return 2;
            }

            var document = new Document();
            var page = new Page(PageSize.Letter);
            document.Pages.Add(page);

            page.Elements.Add(new Label("Hello DynamicPDF (Licensed)", 0, 50, 612, 30, Font.Helvetica, 20, TextAlign.Center));

            // Centered layout (Letter width = 612)
            float barcodeW = 120f;// 200f;
            float barcodeH = 40f;
            float x = (612f - barcodeW) / 2f;

            float y1 = 120f;
            float y2 = y1 + barcodeH + 35f; // height + text space + gap

            //// Barcode 1
            //var b1 = new ceTe.DynamicPDF.PageElements.BarCoding.Code128("RX123456", x, y1, barcodeW, barcodeH)
            //{
            //    ShowText = true,
            //    FontSize = 10
            //};
            //page.Elements.Add(b1);

            // Barcode 2
            //var b2 = new ceTe.DynamicPDF.PageElements.BarCoding.Code128("123456", x, y1, barcodeW, barcodeH)    
            var b2 = new ceTe.DynamicPDF.PageElements.BarCoding.Code128("123456", x, y1,  barcodeH)
            {
                ShowText = true,
                FontSize = 10
            };
            b2.X= (page.Dimensions.Width - b2.GetSymbolWidth()) / 2f; // center after sizing
            page.Elements.Add(b2);


            // --- Add new page for shipping invoice #754568 with barcode ---
            var invoicePage = new Page(PageSize.Letter);
            document.Pages.Add(invoicePage);

            float barcodeh = 40f;
            float y = 120f;

            var invoiceBarcode = new Code128("754568", 0, y, barcodeh)
            {
                XDimension = 1.0f,   // <- key: bar/module width
                ShowText = true,
                FontSize = 10
            };

            // center it AFTER it's sized
            invoiceBarcode.X = (invoicePage.Dimensions.Width - invoiceBarcode.GetSymbolWidth()) / 2f;

            invoicePage.Elements.Add(invoiceBarcode);

            //invoicePage.Elements.Add(new Label("Shipping Invoice #754568", 0, 50, 125, 30, Font.Helvetica, 8, TextAlign.Center));

            //float invoiceBarcodeY = 120f;
            //var invoiceBarcode = new ceTe.DynamicPDF.PageElements.BarCoding.Code128("754568", x, invoiceBarcodeY, barcodeW, barcodeH)
            //{
            //    ShowText = true,
            //    FontSize = 10
            //};
            //invoicePage.Elements.Add(invoiceBarcode);

            string outPath = Path.Combine(AppContext.BaseDirectory, "dynamicpdf_output.pdf");
            document.Draw(outPath);

            Console.WriteLine($"PDF created: {outPath}");
            return 0;
        }
    }
}
