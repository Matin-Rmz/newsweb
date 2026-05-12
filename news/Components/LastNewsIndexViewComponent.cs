using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Services;
using Services.Services;

namespace news.Components
{
    public class LastNewsIndexViewComponent : ViewComponent
        
    {
        INewsRepository newsRepository = new NewsRepository();
        public IViewComponentResult Invoke()
        {
            var content = newsRepository.GetLastNewsIndex();
            return View("GetLastNewsIndex", content);
        }
    }
}
