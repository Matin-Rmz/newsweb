using DataLayer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using ViewModel;

namespace Services.Services
{
    public class NewsGroupRepository : INewsGroupRepository
    {
        NewsDbContext db = new NewsDbContext();

        public void Dispose()
        {
            db.Dispose();
        }

        public PaginationViewModel ArchivePagination(double PageCount, int PageID = 1)
        {
            PaginationViewModel pagination = new PaginationViewModel();
            pagination.PageNumbers = new List<int>();
            int page = Convert.ToInt32(PageCount) + 1;
            if (PageID < 3)
            {
                for (int i = 1; i < 6; i++)
                {
                    if (i < page)
                    {
                        pagination.PageNumbers.Add(i);
                    }
                }
            }
            else
            {
                for (int i = PageID - 2; i <= PageID + 2; i++)
                {
                    if (i < page)
                    {
                        pagination.PageNumbers.Add(i);
                    }
                }
            }

            pagination.PageCount = PageCount;
            pagination.PageID = PageID;

            return pagination;
        }

        public ArchivePageDataViewModel GetArchiveNews(int GroupID, int PageID = 1)
        {
            ArchivePageDataViewModel model = new ArchivePageDataViewModel();
            model.GroupId = GroupID;
            model.GroupName = db.NewsGroups.Find(GroupID).GroupName;
            model.News = new List<NewsItemViewModel>();
            int take = 4;
            int skip = (PageID - 1) * take;
            var news = db.News.Where(n => n.SelectedNewsGroups.FirstOrDefault().GroupId == GroupID).OrderByDescending(n => n.CreatDate)
            .Skip(skip).Take(take).ToList();

            foreach (var item in news)
            {
                model.News.Add(new NewsItemViewModel()
                {
                    NewsID = item.NewsId,
                    Title = item.NewsTitle,
                    ImageName = item.ImageName,
                    CreateDate = DateConvertor.ToShamsi(item.CreatDate),
                    ShortDecription = item.ShortDescription,
                });
            }
            double pCount = Convert.ToDouble(Convert.ToDouble(db.SelectedNewsGroups.Where(n => n.GroupId == GroupID).Count()) / Convert.ToDouble(take));
            model.PageCount = pCount;
            model.Pagination = ArchivePagination(pCount, PageID);
            return model;
        }

        public List<NewsGroupLayotItemViewModel> GetNewsGroups()
        {
            var items = db.NewsGroups.Include(n => n.SelectedNewsGroups).ToList();
            List<NewsGroupLayotItemViewModel> models = new List<NewsGroupLayotItemViewModel>();
            foreach (var item in items)
            {
                models.Add(new NewsGroupLayotItemViewModel()
                {
                    GroupID = item.GroupId,
                    GroupName = item.GroupName,
                    NewsCount = item.SelectedNewsGroups.Count,
                });

            }
            return models;
        }

        public bool Create(NewsGroup newsGroup)
        {
            try
            {
                db.NewsGroups.Add(newsGroup);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(NewsGroup newsGroup)
        {
            try
            {
                db.NewsGroups.Update(newsGroup);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(int GroupID)
        {
            try
            {
                var group = db.NewsGroups.Find(GroupID);
                var News = db.SelectedNewsGroups.Where(n => n.GroupId == GroupID).ToList();

                foreach (var item in News)
                {
                    db.SelectedNewsGroups.Remove(item);
                    db.SaveChanges();
                }
                db.NewsGroups.Remove(group);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public NewsGroup GetByID(int GroupID)
        {
            return db.NewsGroups.Find(GroupID);
        }
    }
}
