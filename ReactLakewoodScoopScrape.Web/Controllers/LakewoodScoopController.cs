using Microsoft.AspNetCore.Mvc;
using ReactLakewoodScoopScrape.Web.Services;

namespace ReactLakewoodScoopScrape.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LakewoodScoopController : ControllerBase
    {
        [HttpGet("scrapelakewoodscoop")]
        public List<LakewoodScoopPost> ScrapeLakewoodScoop()
        {
            return LakewoodScoopScraper.Scrape();
        }
    }
}