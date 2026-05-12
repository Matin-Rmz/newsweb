using Microsoft.AspNetCore.Mvc;
using Services;

namespace news.Controllers
{
    public class SearchController : Controller
    {
        INewsRepository newsRepository = new NewsRepository();
        public IActionResult Index(string q = "")
        {
            var content = newsRepository.GetSearchedNews(q);
            return View(content);
        }
        public IActionResult GetSearched(string q = "",int PageID = 1)
        {
           return ViewComponent( "SearchedNews",new {q = q , PageID = PageID});
        }
    }
}
