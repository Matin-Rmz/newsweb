using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;

namespace Services
{
    public interface INewsGroupRepository : IDisposable
    {
        public ArchivePageDataViewModel GetArchiveNews(int GroupID, int PageID = 1);
        public List<NewsGroupLayotItemViewModel> GetNewsGroups();
        public PaginationViewModel ArchivePagination(double PageCount ,int PageID = 1);

        public bool Create(NewsGroup newsGroup);
        public bool Update(NewsGroup newsGroup);
        public bool Delete(int GroupID);

        public NewsGroup GetByID(int GroupID);

    }
}
