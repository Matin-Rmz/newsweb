using Microsoft.AspNetCore.Mvc;
using Services.Services;
using Services;

namespace news.Components
{
    public class NewsGroupNavbarViewComponent : ViewComponent
    {
        INewsGroupRepository newsGroupRepository = new NewsGroupRepository();

        public IViewComponentResult Invoke()
        {
            var content = newsGroupRepository.GetNewsGroups();
            return View("GetNewsGroupNavbar", content);
        }
    }
}
