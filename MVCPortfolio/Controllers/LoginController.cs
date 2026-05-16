using MVCPortfolio.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace MVCPortfolio.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        // GET: Login
        
        DBPortfolioEntities db = new DBPortfolioEntities();
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(Admin adm)
        {
            var values = db.Admin.FirstOrDefault(x => x.Username == adm.Username && x.Password == adm.Password);
            if (values != null)
            {
                FormsAuthentication.SetAuthCookie(values.Username, false);
                Session["Username"] = values.Username.ToString();
                ViewBag.BasariliMi = true;
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                ViewBag.BasariliMi = false;
                return View();
            }
        }
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Index");
        }
        
    }
}