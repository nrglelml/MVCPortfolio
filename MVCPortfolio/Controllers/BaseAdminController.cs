using MVCPortfolio.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCPortfolio.Controllers
{
    public class BaseAdminController : Controller
    {
        protected DBPortfolioEntities db = new DBPortfolioEntities();

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["Username"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary(
                        new { controller = "Login", action = "Index" }
                    )
                );
                return;
            }
            ViewBag.UnreadMessageCount = db.Contact.Count();
            ViewBag.CertificateCount = db.Certificates.Count();
            ViewBag.SkillCount = db.Skills.Count();
            ViewBag.ExperienceCount = db.Experiences.Count();
            base.OnActionExecuting(filterContext);
        }
    }
}