namespace ReactLakewoodScoopScrape.Web.Services
{
    public class LakewoodScoopPost
    {
        public string Title { get; set; }
        public string? Url { get; set; }
        public string? Text { get; set; }
        public string ImageSource { get; set; }
        public int CommentsAmount { get; set; }
    }
}
