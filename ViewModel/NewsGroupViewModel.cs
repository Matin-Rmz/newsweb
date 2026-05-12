 using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class ArchivePageDataViewModel
    {
        public List<NewsItemViewModel> News { get; set; }
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public string q { get; set; }

        public double PageCount { get; set; }
        public PaginationViewModel Pagination { get; set; }
    }

    public class PaginationViewModel
    {
        public List<int> PageNumbers { get; set; }

        public int PageID { get; set; }


        public double PageCount { get; set; }
    }


    public class NewsGroupLayotItemViewModel
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public int NewsCount { get; set; }
    }

}
