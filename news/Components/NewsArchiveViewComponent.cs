using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Services;

namespace news.Components
{
    public class NewsArchiveViewComponent : ViewComponent
    {
        INewsGroupRepository newsGroupRepository = new NewsGroupRepository();

        public IViewComponentResult Invoke(int GroupID , int PageID = 1)
        {
            var content = newsGroupRepository.GetArchiveNews(GroupID , PageID);
            return View("GetNewsArchive", content);
        }
    }
}
