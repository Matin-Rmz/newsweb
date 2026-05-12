using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Services;
namespace news.Components
{
    public class PopularNewsLayoutViewComponent : ViewComponent
    {   
        INewsRepository newsRepository = new NewsRepository();
        public IViewComponentResult Invoke()
        {
            var content = newsRepository.GetPopularNews();
            return View("GetPopularNewsLayout", content);
        }
    }
}
