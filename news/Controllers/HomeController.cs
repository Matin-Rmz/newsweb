using Microsoft.AspNetCore.Mvc;
using news.Models;
using Services;
using System.Diagnostics;

namespace news.Controllers
{
    public class HomeController : Controller
    {   
        INewsRepository newsRepository = new NewsRepository();

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var content = newsRepository.GetSliders();
            return View(content);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}