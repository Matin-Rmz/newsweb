using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface IAccountRepository : IDisposable
    {
        public bool AdminVerification(string UserName , string Password);
        public User GetUserByUsername(string UserName);
    }
}
