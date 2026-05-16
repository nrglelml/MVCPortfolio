using Microsoft.Ajax.Utilities;
using MVCPortfolio.Models.Entity;
using MVCPortfolio.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCPortfolio.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        DBPortfolioEntities db = new DBPortfolioEntities();
        public ActionResult Index()
        {
            if (TempData["FormSuccess"] != null)
                ViewBag.FormSuccess = true;
            var model = new HomeViewModel
            {
                AboutMe = db.AboutMe.FirstOrDefault(),
                SocialMedias = db.SocialMedia.ToList()
            };
            return View(model);
        }

        public PartialViewResult AboutPartial()
        {
            var values = db.AboutMe.Take(1).ToList();
            return PartialView(values);
        }

        public PartialViewResult SkillsPartial()
        {
            var values = db.Skills.ToList();    
            return PartialView(values);
        }
        public ActionResult SkillDetail(int id)
        {
            var skill= db.Skills.Find(id);
            if (skill == null) return HttpNotFound();

            ViewBag.SkillTitle = skill.SkillTitle;
            ViewBag.SkillImage = skill.SkillImage;
            var project = db.Projects.Where(p => p.SkillID == id && p.IsActive == true).ToList();
           
            return View(project);
        }

        public PartialViewResult ExperiencePartial()
        {
            var model = new HomeViewModel
            {
                Educations = db.Educations.ToList(),
                Experiences = db.Experiences.ToList()
            };
            return PartialView(model);
        }
        public PartialViewResult CertificatePartial()
        {
            var model = new HomeViewModel
            {
                Certificates = db.Certificates.ToList()
            };
            return PartialView(model);
        }
      

        public PartialViewResult InterestPartial()
        {
            var model=db.Interests.ToList();
            return PartialView(model);
        }
        public PartialViewResult ContactPartial()
        {
            var model = new HomeViewModel
            {
                AboutMe = db.AboutMe.FirstOrDefault(),
                Contact = new Contact()
            };
            return PartialView(model);
        }
        [HttpPost]
        public ActionResult Contact(Contact c)
        {
            db.Contact.Add(c);
            db.SaveChanges();
            TempData["Form Success"] = true;
            return RedirectToAction("Index");
        }


        public PartialViewResult Footer()
        {
            var model = new HomeViewModel
            {
                AboutMe = db.AboutMe.FirstOrDefault(),
                SocialMedias = db.SocialMedia.ToList()
            };
            return PartialView(model);
        }

    }
}