using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using ViewModel;

namespace news.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("Admin/News")]
    public class NewsController : Controller
    {
        INewsRepository newsRepository = new NewsRepository();
        public IActionResult Index()
        {
            var content = newsRepository.GetNews();
            return View(content);
        }

        [Route("GetNews")]
        public IActionResult GetNews(int PageID = 1)
        {
            return ViewComponent("AdminNews", new { PageID = PageID });
        }

        [Route("Create")]

        public IActionResult Create()
        {
            var content = newsRepository.GetModelforCreate();
            return View(content);
        }

        [HttpPost]
        [Route("Create")]
        public IActionResult Create(NewsCrudViewModel newsmodel , IFormFile Image)
        {
            if (newsRepository.Create(newsmodel , Image))
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Message = "هنگام عملیات خطایی رخ داد لطفا مجددا تلاش کنید";
                return View();
            }
        }

        [Route("Update/{NewsID}")]

        public IActionResult Update(int NewsID)
        {
            var content = newsRepository.GetModelforUpdate(NewsID);
            return View(content);
        }

        [HttpPost]
        [Route("Update/{NewsID}")]
        public IActionResult Update(NewsCrudViewModel newsmodel, IFormFile Image)
        {
            if (newsRepository.Update(newsmodel, Image))
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Message = "هنگام عملیات خطایی رخ داد لطفا مجددا تلاش کنید";
                return View();
            }
        }


        [Route("Delete/{NewsID}")]

        public IActionResult Delete(int NewsID)
        {
            var content = newsRepository.GetByID(NewsID);
            return View(content);
        }

        [HttpPost]
        [Route("Delete/{NewsID}")]
        public IActionResult Delete(DataLayer.News news)
        {
            if (newsRepository.Delete(news.NewsId)) 
            {
                return RedirectToAction("Index");
            }
            else 
            {
                ViewBag.Message = "هنگام عملیات خطایی رخ داد لطفا مجددا تلاش کنید";
                return View();
            }
        }
    }
}
