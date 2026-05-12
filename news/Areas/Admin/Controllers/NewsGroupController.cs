using DataLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Services;

namespace news.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("Admin/NewsGroups")]
    public class NewsGroupController : Controller
    {

        INewsGroupRepository newsgrouprepository = new NewsGroupRepository();

        public IActionResult Index()
        {
            var content = newsgrouprepository.GetNewsGroups();
            return View(content);
        }

        [Route("Create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Route("Create")]
        public IActionResult Create(NewsGroup newsGroup)
        {
            if (newsgrouprepository.Create(newsGroup))
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Message = "هنگام عملیات خطایی رخ داد لطفا مجددا تلاش کنید";
                return View();
            }

        }



        [Route("Update/{GroupID}")]
        public IActionResult Update(int GroupID)
        {
            var content = newsgrouprepository.GetByID(GroupID);
            return View(content);
        }
       
        
        [HttpPost]
        [Route("Update/{GroupID}")]
        public IActionResult Update(NewsGroup newsGroup)
        {
            if (newsgrouprepository.Update(newsGroup))
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Message = "هنگام عملیات خطایی رخ داد لطفا مجددا تلاش کنید";
                return View();
            }

        }


        [Route("Delete/{GroupID}")]
        public IActionResult Delete(int GroupID)
        {
            var content = newsgrouprepository.GetByID(GroupID);
            return View(content);
        }

        [HttpPost]
        [Route("Delete/{GroupID}")]
        public IActionResult Delete(NewsGroup newsGroup)
        {
            if (newsgrouprepository.Delete(newsGroup.GroupId))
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
