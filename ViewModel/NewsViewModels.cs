using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{   public class NewsCrudViewModel 
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ShortDescription { get; set; }
        public string ImageName { get; set; }
        public int NewsID { get; set; }
        public bool IsSlider { get; set; }
        public List<NewsGroupLayotItemViewModel> Groups { get; set; }
        public List<int> SelectedGroups { get; set; }

    }
    public class NewsPageDataViewModel
    {
        public int NewsID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ShortDescription { get; set; }
        public string CreatDate { get; set; }
        public List<string> Tags { get; set; }

    }
    public class LastNewsItemViewModel
    {
        public int NewsID { get; set; }
        public string Title { get; set; }
        public string CreateDate { get; set; }
        public string ShortDescription { get; set; }

        public string ImageName { get; set; }
    }
    public class NewsItemViewModel
    {
        public int NewsID { get; set; }
        public string Title { get; set; }
        public string ShortDecription { get; set; }
        public string ImageName { get; set; }
        public string CreateDate { get; set; }

    }
    public class SliderViewModels
    {
        public int NewsID { get; set; }
        public string Title { get; set; }
        public string ShortDecription { get; set; }
        public string ImageName { get; set; }
        public string CreateDate { get; set; }

    }
    public class PopularNewsItemViewModel
    {
        public int NewsID { get; set; }
        public string Title { get; set; }
        public string CreateDate { get; set; }
        public string ImageName { get; set; }
    }


    public class AdminNewsItemViewModel
    {
        public int NewsID { get; set; }
        public string Title { get; set; }
        public string GroupName { get; set; }
        public string CreateDate { get; set; }

    }
    public class AdminNewsPageDataViewModel 
    {
        public List<AdminNewsItemViewModel> News { get; set; }
        public PaginationViewModel Pagination { get; set; }
        public double PageCount { get; set; }
    }
}
