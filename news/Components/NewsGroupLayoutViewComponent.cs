using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Services;

namespace news.Components
{
    public class NewsGroupLayoutViewComponent : ViewComponent
    {
        INewsGroupRepository newsGroupRepository = new NewsGroupRepository();

        public IViewComponentResult Invoke()
        {
            var content = newsGroupRepository.GetNewsGroups();
            return View("GetNewsGroupLayout", content);
        }

    }
}
