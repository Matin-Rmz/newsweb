using Microsoft.AspNetCore.Mvc;
using Services;

namespace news.Controllers
{
    public class NewsController : Controller
    {   INewsRepository newsRepository = new NewsRepository();
        public IActionResult Index(int NewsID)
        {
            return View();
        }
    }
}
