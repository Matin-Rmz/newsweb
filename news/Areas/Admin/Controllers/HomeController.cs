using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace news.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("Admin")]
    public class HomeController : Controller
    {


        public IActionResult Index()
        {
            return View();
        }
    }
}
