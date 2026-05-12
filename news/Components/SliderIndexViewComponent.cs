using Microsoft.AspNetCore.Mvc;
using Services;

namespace news.Components
{

    public class SliderIndexViewComponent : ViewComponent

    {
        INewsRepository newsRepository = new NewsRepository();
        public IViewComponentResult Invoke()
        {
            var content = newsRepository.GetSliders();
            return View("GetSliderIndex", content);
        }
    }

}
