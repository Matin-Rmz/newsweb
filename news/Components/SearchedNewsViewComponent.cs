using Microsoft.AspNetCore.Mvc;
using Services;

namespace news.Components
{
    public class SearchedNewsViewComponent : ViewComponent
    {
        INewsRepository newsRepository = new NewsRepository();
        public IViewComponentResult Invoke(string q = "" , int PageID =1)
        {
            var content = newsRepository.GetSearchedNews(q, PageID);
            return View("GetSearchedNews", content);
        }
    }
}
