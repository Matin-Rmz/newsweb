using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Services;

namespace news.Controllers
{
    public class NewsGroupController : Controller
    {
        INewsGroupRepository newsGroupRepository = new NewsGroupRepository();

        [Route("Archive/{GroupID}")]
        public IActionResult Index(int GroupID)
        {
            var content = newsGroupRepository.GetArchiveNews(GroupID);
            return View(content);
        }

        public IActionResult GetNews(int GroupID , int PageID = 1)
        {
            return ViewComponent("NewsArchive" , new { GroupID = GroupID, PageID = PageID });
        }
    }
}
