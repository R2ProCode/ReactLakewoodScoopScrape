using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace ReactLakewoodScoopScrape.Web.Services
{
    public static class LakewoodScoopScraper
    {
        public static List<LakewoodScoopPost> Scrape()
        {
            var html = GetLakewoodScoopHtml();
            return ParseLakewoodScoopHtml(html);
        }

        private static List<LakewoodScoopPost> ParseLakewoodScoopHtml(string html)
        {
            var document = new HtmlParser().ParseDocument(html);

            var posts = new List<LakewoodScoopPost>();

            foreach (var postElement in document.QuerySelectorAll(".td_module_wrap"))
            {   
                var titleLink = postElement.QuerySelector(".entry-title a");
                var title = titleLink.TextContent.Trim();

                var imageElement = postElement.QuerySelector(".td-module-thumb [data-img-url], .td-module-thumb img");

                var imageSource = imageElement?.GetAttribute("data-img-url")
                               ?? imageElement?.GetAttribute("src");

                var text = postElement.QuerySelector(".td-excerpt")?.TextContent.Trim();
                var commentsText = postElement.QuerySelector(".td-module-comments").TextContent.Trim();

                posts.Add(new LakewoodScoopPost
                {
                    Title = title,
                    Url = titleLink.GetAttribute("href"),
                    ImageSource = imageSource,
                    Text = text,
                    CommentsAmount = int.TryParse(commentsText, out var count) ? count : 0
                });
            }

            return posts;
        }

        static string GetLakewoodScoopHtml()
        {
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate,
                UseCookies = true
            };
            var client = new HttpClient(handler);
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/148.0.0.0 Safari/537.36");
            var html = client.GetStringAsync($"https://thelakewoodscoop.com/").Result;
            return html;
        }
    }
}