using DataLayer;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;

namespace Services
{
    public interface INewsRepository : IDisposable
    {
        //public NewsPageDataViewModel GetNewsPage(int NewsID);
        public AdminNewsPageDataViewModel GetNews(int PageID = 1);
        public List<SliderViewModels> GetSliders();
        public List<PopularNewsItemViewModel> GetPopularNews();
        public List<LastNewsItemViewModel> GetLastNewsIndex();
        public ArchivePageDataViewModel GetSearchedNews(string q = "", int PageID = 1);
        public bool Delete(int NewsID);
        public News GetByID(int NewsID);
        public bool Create(NewsCrudViewModel newsmodels , IFormFile Image);
        public bool Update(NewsCrudViewModel newsmodels , IFormFile Image);
        public NewsCrudViewModel GetModelforCreate();
        public NewsCrudViewModel GetModelforUpdate(int NewsID);


    }
}
