using Microsoft.AspNetCore.Mvc;
using Services;

namespace news.Components
{
    public class AdminNewsViewComponent : ViewComponent
    {
        INewsRepository newsRepository = new NewsRepository();
        public IViewComponentResult Invoke( int PageID)
        {
            var content = newsRepository.GetNews(PageID);
            return View("GetAdminNews", content);
        }
    }
}
