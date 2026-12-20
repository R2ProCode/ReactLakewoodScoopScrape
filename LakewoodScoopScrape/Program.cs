using PuppeteerSharp;
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace LakewoodScoopScrape
{
    internal class Program
    {
        private static readonly HttpClient Client = new();

        static async Task Main(string[] args)
        {
            var html = await GetLakewoodScoopHtmlAsync();

            string filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "lakewoodscoop.html");

            
            File.WriteAllText(filePath, html);

            Console.WriteLine($"HTML saved to {filePath}");

            using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = false,
                ExecutablePath =
                    @"C:\Program Files\Google\Chrome\Application\chrome.exe"
            });

            var page = await browser.NewPageAsync();

            await page.SetViewportAsync(new ViewPortOptions
            {
                Width = 1000,
                Height = 800
            });

            await page.GoToAsync(new Uri(filePath).AbsoluteUri);

            Console.WriteLine("Press any key to close Chrome.");
            Console.ReadKey(true);
        }

        static async Task<string> GetLakewoodScoopHtmlAsync()
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "https://r.jina.ai/https://thelakewoodscoop.com/");

            request.Headers.Add("X-Return-Format", "html");
            request.Headers.Add("X-No-Cache", "true");

            using var response = await Client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
    }
}