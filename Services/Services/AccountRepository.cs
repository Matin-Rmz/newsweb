using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services
{
    public class AccountRepository : IAccountRepository
    {
        NewsDbContext db = new NewsDbContext();
        public bool AdminVerification(string UserName, string Password)
        {
            if (db.Users.Any(u => u.UserName == UserName && u.Password == Password))
            {
                return true;
            }
            else { return false; }
        }

        public void Dispose()
        {
            db.Dispose();
        }

        public User GetUserByUsername(string UserName)
        {
            return db.Users.FirstOrDefault(u => u.UserName == UserName);
        }
    }
}
