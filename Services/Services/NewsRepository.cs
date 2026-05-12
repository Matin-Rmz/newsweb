using DataLayer;
using Microsoft.AspNetCore.Http;
using Services;
using Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Utilities;
using ViewModel;

namespace Services
{
    public class NewsRepository : INewsRepository
    {
        NewsDbContext db = new NewsDbContext();



        public bool Delete(int NewsID)
        {
            try
            {
                var news = db.News.Find(NewsID);
                if (db.SelectedNewsGroups.Any(n => n.NewsId == NewsID))
                {
                    var groups = db.SelectedNewsGroups.Where(n => n.NewsId == NewsID).ToList();
                    foreach (var group in groups)
                    {
                        db.SelectedNewsGroups.Remove(group);
                        db.SaveChanges();
                    }

                }
                db.News.Remove(news);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void Dispose()
        {
            db.Dispose();
        }

        public News GetByID(int NewsID)
        {
            return db.News.Find(NewsID);
        }

        public List<LastNewsItemViewModel> GetLastNewsIndex()
        {
            List<LastNewsItemViewModel> lastNews = new List<LastNewsItemViewModel>();
            var items = db.News.OrderByDescending(n => n.CreatDate).Take(6).ToList();
            foreach (var item in items)
            {
                lastNews.Add(new LastNewsItemViewModel()
                {
                    Title = item.NewsTitle,
                    NewsID = item.NewsId,
                    CreateDate = DateConvertor.ToShamsi(item.CreatDate),
                    ImageName = item.ImageName,
                    ShortDescription = item.ShortDescription,
                });
            }
            return lastNews;
        }



        public AdminNewsPageDataViewModel GetNews(int PageID = 1)
        {
            int take = 8;
            int skip = (PageID - 1) * take;

            AdminNewsPageDataViewModel model = new AdminNewsPageDataViewModel();
            model.News = new List<AdminNewsItemViewModel>();
            var news = db.News.OrderByDescending(n => n.CreatDate).Skip(skip).Take(take).ToList();
            foreach (var item in news)
            {
                List<int> groupid = db.SelectedNewsGroups.Where(n => n.NewsId == item.NewsId).Select(n => n.GroupId).ToList();
                List<string> groupname = new List<string>();
                foreach (var id in groupid)
                {
                    groupname.Add(db.NewsGroups.Find(id).GroupName);
                }

                model.News.Add(new AdminNewsItemViewModel
                {
                    NewsID = item.NewsId,
                    Title = item.NewsTitle,
                    CreateDate = DateConvertor.ToShamsi(item.CreatDate),
                    GroupName = string.Join(",", groupname)
                });
            }
            INewsGroupRepository newsGroupRepository = new NewsGroupRepository();
            double pCount = Convert.ToDouble(Convert.ToDouble(db.News.Count()) / Convert.ToDouble(take));
            model.PageCount = pCount;
            model.Pagination = newsGroupRepository.ArchivePagination(pCount, PageID);
            return model;
        }

        //public NewsPageDataViewModel GetNewsPage(int NewsID)
        //{
        //    var news = GetByID(NewsID);
        //}

        public List<PopularNewsItemViewModel> GetPopularNews()
        {
            List<PopularNewsItemViewModel> popularNews = new List<PopularNewsItemViewModel>();
            var items = db.News.OrderByDescending(n => n.View).Take(5).ToList();
            foreach (var item in items)
            {
                popularNews.Add(new PopularNewsItemViewModel()
                {
                    Title = item.NewsTitle,
                    NewsID = item.NewsId,
                    CreateDate = DateConvertor.ToShamsi(item.CreatDate),
                    ImageName = item.ImageName,

                });
            }
            return popularNews;
        }

        public ArchivePageDataViewModel GetSearchedNews(string q = "", int PageID = 1)
        {
            ArchivePageDataViewModel model = new ArchivePageDataViewModel() { q = q };
            model.News = new List<NewsItemViewModel>();
            int take = 2;
            int skip = (PageID - 1) * take;
            var news = db.News.Where(n => n.NewsTitle.Contains(q) || n.ShortDescription.Contains(q)).OrderByDescending(n => n.CreatDate).Skip(skip).Take(take).ToList();

            foreach (var item in news)
            {
                model.News.Add(new NewsItemViewModel()
                {
                    Title = item.NewsTitle,
                    NewsID = item.NewsId,
                    CreateDate = DateConvertor.ToShamsi(item.CreatDate),
                    ImageName = item.ImageName,
                    ShortDecription = item.ShortDescription,
                });
            }
            INewsGroupRepository newsGroupRepository = new NewsGroupRepository();
            double pCount = Convert.ToDouble(Convert.ToDouble(db.News.Where(n => n.NewsTitle.Contains(q) || n.ShortDescription.Contains(q)).Count()) / Convert.ToDouble(take));
            model.PageCount = pCount;
            model.Pagination = newsGroupRepository.ArchivePagination(pCount, PageID);
            return model;
        }

        public List<SliderViewModels> GetSliders()
        {
            List<SliderViewModels> sliders = new List<SliderViewModels>();
            var items = db.News.Where(n => n.IsSlider.Equals(true)).ToList();
            foreach (var item in items)
            {
                sliders.Add(new SliderViewModels()
                {
                    NewsID = item.NewsId,
                    Title = item.NewsTitle,
                    ShortDecription = item.ShortDescription,
                    ImageName = item.ImageName,
                    CreateDate = DateConvertor.ToShamsi(item.CreatDate),
                });
            }
            return sliders;

        }

        public bool Update(NewsCrudViewModel newsmodels, IFormFile Image)
        {
            throw new NotImplementedException();
        }

        public NewsCrudViewModel GetModelforCreate()
        {
            NewsCrudViewModel model = new NewsCrudViewModel();
            model.Groups = new List<NewsGroupLayotItemViewModel>();

            var groups = db.NewsGroups.ToList();
            foreach (var group in groups)
            {
                model.Groups.Add(new NewsGroupLayotItemViewModel()
                {
                    GroupID = group.GroupId,
                    GroupName = group.GroupName,
                });
            }
            return model;
        }

        public NewsCrudViewModel GetModelforUpdate(int NewsID)
        {
            var news = GetByID(NewsID);
            NewsCrudViewModel model = new NewsCrudViewModel()
            {
                NewsID = NewsID,
                Description = news.Description,
                ShortDescription = news.ShortDescription,
                ImageName = news.ImageName,
                IsSlider = news.IsSlider,
                Title = news.NewsTitle,
            };
            #region Groups
            model.Groups = new List<NewsGroupLayotItemViewModel>();

            var groups = db.NewsGroups.ToList();
            foreach (var group in groups)
            {
                model.Groups.Add(new NewsGroupLayotItemViewModel()
                {
                    GroupID = group.GroupId,
                    GroupName = group.GroupName,
                });
            }
            #endregion Groups

            #region SelectedGroups
            model.SelectedGroups = db.SelectedNewsGroups.Where(n => n.NewsId == NewsID).Select(n => n.GroupId).ToList();
            #endregion SelectedGroups

            return model;
        }

        public bool Create(NewsCrudViewModel newsmodels, IFormFile Image)
        {
            try
            {
                if (newsmodels.SelectedGroups.Any())
                {
                    newsmodels.ImageName = Guid.NewGuid().ToString().Replace("-", " ") + Path.GetExtension(Image.FileName);
                    string fullpath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/ProductImages", newsmodels.ImageName);
                    using (var stream = new FileStream(fullpath, FileMode.Create))
                    {
                        Image.CopyTo(stream);
                    }
                    News news = new News()
                    {
                        NewsTitle = newsmodels.Title,
                        ShortDescription = newsmodels.ShortDescription,
                        Description = newsmodels.Description,
                        IsSlider = newsmodels.IsSlider,
                        View = 0,
                        ImageName = newsmodels.ImageName,
                        CreatDate = DateTime.Now,
                    };
                    db.News.Add(news);
                    db.SaveChanges();

                    foreach (var groupId in newsmodels.SelectedGroups)
                    {
                        db.SelectedNewsGroups.Add(new SelectedNewsGroup()
                        {
                            GroupId = groupId,
                            NewsId= news.NewsId,
                        });
                        db.SaveChanges();
                    }
                    return true;
                }
                return false;
            }
            catch
            {

                return false;
            }
        }
    }
}
