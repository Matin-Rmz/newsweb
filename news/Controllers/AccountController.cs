using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Services;
using System.Security.Claims;
using ViewModel;

namespace news.Controllers
{
    public class AccountController : Controller
    {
        IAccountRepository accountRepository = new AccountRepository();
        public IActionResult Index()
        {
            return View();
        }
        [Route("LogOut")]
        public IActionResult LogOut()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/");
        }

        [Route("Login")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login(LoginViewModel model)
        {
            if (accountRepository.AdminVerification(model.UserName, model.Password))
            {
                var user = accountRepository.GetUserByUsername(model.UserName);
                var claims = new List<Claim>()
{
                 new Claim(ClaimTypes.NameIdentifier,user.UserId.ToString()),
                 new Claim(ClaimTypes.Name,user.UserName)
};
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                var properties = new AuthenticationProperties
                {

                    IsPersistent = model.RememberMe,

                };
                HttpContext.SignInAsync(principal, properties);

                
                return Redirect("/");
            }
            else
            {
                ViewBag.Message = "کاربری یافت نشد.";
                return View();
            }

        }
    }
}
