using DataLayer;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    internal class UnitOfWork
    {

        NewsDbContext db = new NewsDbContext();


        private GenericRepository<News> _NewsRepository;

        public GenericRepository<News> NewsRepository
        {
            get
            {
                if (_NewsRepository == null)
                {
                    _NewsRepository = new GenericRepository<News>(db);
                }
                return _NewsRepository;
            }
        }

        private GenericRepository<NewsGroup> _NewsGroupRepository;

        public GenericRepository<NewsGroup> NewsGroupRepository
        {
            get
            {
                if (_NewsGroupRepository == null)
                {
                    _NewsGroupRepository = new GenericRepository<NewsGroup>(db);
                }
                return _NewsGroupRepository;
            }
        }

        private GenericRepository<Comment> _CommentRepository;

        public GenericRepository<Comment> CommentRepository
        {
            get
            {
                if (_CommentRepository == null)
                {
                    _CommentRepository = new GenericRepository<Comment>(db);
                }
                return _CommentRepository;
            }
        }

        private GenericRepository<NewsTag> _NewsTagRepository;

        public GenericRepository<NewsTag> NewsTagRepository
        {
            get
            {
                if (_NewsTagRepository == null)
                {
                    _NewsTagRepository = new GenericRepository<NewsTag>(db);
                }
                return _NewsTagRepository;
            }
        }

        private GenericRepository<SelectedNewsGroup> _SelectedNewsGroupRepository;

        public GenericRepository<SelectedNewsGroup> SelectedNewsGroupTagRepository
        {
            get
            {
                if (_SelectedNewsGroupRepository == null)
                {
                    _SelectedNewsGroupRepository = new GenericRepository<SelectedNewsGroup>(db);
                }
                return _SelectedNewsGroupRepository;
            }
        }
        private GenericRepository<SiteVisit> _SiteVisitTagRepository;

        public GenericRepository<SiteVisit> SiteVisitTagRepository
        {
            get
            {
                if (_SiteVisitTagRepository == null)
                {
                    _SiteVisitTagRepository = new GenericRepository<SiteVisit>(db);
                }
                return _SiteVisitTagRepository;
            }
        }

        private GenericRepository<User> _UserTagRepository;

        public GenericRepository<User> UserTagRepository
        {
            get
            {
                if (_UserTagRepository == null)
                {
                    _UserTagRepository = new GenericRepository<User>(db);
                }
                return _UserTagRepository;
            }
        }
        public void Save()
        {
            db.SaveChanges();
        }

        public void Dispose()
        {
            db.Dispose();
        }
    }
}

