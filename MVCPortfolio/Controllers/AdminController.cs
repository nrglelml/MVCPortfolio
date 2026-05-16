using MVCPortfolio.Models.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCPortfolio.Models.ViewModels;

namespace MVCPortfolio.Controllers
{
    [Authorize]
    public class AdminController : BaseAdminController
    {
        // GET: Admin

        
        public ActionResult Index()
        {
            var model = new HomeViewModel
            {
                Contacts = db.Contact.Take(3).ToList(),
                Certificates = db.Certificates.OrderByDescending(c => c.IssueDate).Take(3).ToList(),
            };
            return View(model);
        }
        public ActionResult About()
        {
            var values = db.AboutMe.Take(1).ToList();
            return View(values);
          
        }
        [HttpPost]
        public ActionResult UpdateAbout(AboutMe model, HttpPostedFileBase ImageFile)
        {
            var existing = db.AboutMe.Find(model.ID);
            if (existing == null) return HttpNotFound();

            existing.Name = model.Name;
            existing.Surname = model.Surname;
            existing.Phone = model.Phone;
            existing.Mail = model.Mail;
            existing.Birthday = model.Birthday;
            existing.Degree = model.Degree;
            existing.City = model.City;
            existing.Address = model.Address;
            existing.Description = model.Description;
            existing.Title = model.Title;

            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                var ext = Path.GetExtension(ImageFile.FileName).ToLower();

                if (!string.IsNullOrEmpty(existing.Image))
                {
                    var oldFileName = Path.GetFileName(existing.Image); 
                    var oldPath = Path.Combine(Server.MapPath("~/uploads/"), oldFileName);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var fileName = Guid.NewGuid().ToString() + ext;
                var savePath = Server.MapPath("~/uploads/");

                if (!Directory.Exists(savePath))
                    Directory.CreateDirectory(savePath);

                ImageFile.SaveAs(Path.Combine(savePath, fileName));
                existing.Image = fileName;
            }
            db.SaveChanges();
            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction("About");
        }
        // ==================== SKILLS ====================

        public ActionResult Skills()
        {
            var values = db.Skills.OrderBy(s => s.DisplayOrder).ToList();
            return View(values);
        }

        [HttpPost]
        public ActionResult AddSkill(Skills model, HttpPostedFileBase SkillImageFile)
        {
            if (SkillImageFile != null && SkillImageFile.ContentLength > 0)
            {
                var ext = Path.GetExtension(SkillImageFile.FileName).ToLower();
                var fileName = Guid.NewGuid().ToString() + ext;
                var savePath = Server.MapPath("~/uploads/");
                if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
                SkillImageFile.SaveAs(Path.Combine(savePath, fileName));
                model.SkillImage = fileName;
            }

            model.IsActive = true;
            model.CreatedAt = DateTime.Now;
            db.Skills.Add(model);
            db.SaveChanges();
            TempData["Success"] = "Skill added successfully.";
            return RedirectToAction("Skills");
        }

        [HttpPost]
        public ActionResult UpdateSkill(Skills model, HttpPostedFileBase SkillImageFile)
        {
            var existing = db.Skills.Find(model.ID);
            if (existing == null) return HttpNotFound();

            existing.SkillTitle = model.SkillTitle;
            existing.DisplayOrder = model.DisplayOrder;
            existing.IsActive = model.IsActive;

            if (SkillImageFile != null && SkillImageFile.ContentLength > 0)
            {
                var ext = Path.GetExtension(SkillImageFile.FileName).ToLower();

                if (!string.IsNullOrEmpty(existing.SkillImage))
                {
                    var oldPath = Path.Combine(Server.MapPath("~/uploads/"), Path.GetFileName(existing.SkillImage));
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }

                var fileName = Guid.NewGuid().ToString() + ext;
                var savePath = Server.MapPath("~/uploads/");
                if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
                SkillImageFile.SaveAs(Path.Combine(savePath, fileName));
                existing.SkillImage = fileName;
            }

            db.SaveChanges();
            TempData["Success"] = "Skill updated successfully.";
            return RedirectToAction("Skills");
        }

        [HttpPost]
        public ActionResult DeleteSkill(int id)
        {
            var skill = db.Skills.Find(id);
            if (skill == null) return HttpNotFound();

            // Skill image sil
            if (!string.IsNullOrEmpty(skill.SkillImage))
            {
                var path = Path.Combine(Server.MapPath("~/uploads/"), Path.GetFileName(skill.SkillImage));
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }

            db.Skills.Remove(skill);
            db.SaveChanges();
            TempData["Success"] = "Skill deleted.";
            return RedirectToAction("Skills");
        }

        // ==================== PROJECTS ====================

        public ActionResult Projects(int skillId)
        {
            var skill = db.Skills.Find(skillId);
            if (skill == null) return HttpNotFound();

            ViewBag.SkillID = skillId;
            ViewBag.SkillTitle = skill.SkillTitle;
            ViewBag.SkillImage = skill.SkillImage;

            var projects = db.Projects.Where(p => p.SkillID == skillId).ToList();
            return View(projects);
        }

        [HttpPost]
        public ActionResult AddProject(Projects model, HttpPostedFileBase ProjectImageFile)
        {
            if (ProjectImageFile != null && ProjectImageFile.ContentLength > 0)
            {
                var ext = Path.GetExtension(ProjectImageFile.FileName).ToLower();
                var fileName = Guid.NewGuid().ToString() + ext;
                var savePath = Server.MapPath("~/uploads/");
                if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
                ProjectImageFile.SaveAs(Path.Combine(savePath, fileName));
                model.ProjectImage = fileName;
            }

            model.IsActive = true;
            model.CreatedAt = DateTime.Now;
            db.Projects.Add(model);
            db.SaveChanges();
            TempData["Success"] = "Project added successfully.";
            return RedirectToAction("Projects", new { skillId = model.SkillID });
        }

        [HttpPost]
        public ActionResult UpdateProject(Projects model, HttpPostedFileBase ProjectImageFile)
        {
            var existing = db.Projects.Find(model.ID);
            if (existing == null) return HttpNotFound();

            existing.ProjectTitle = model.ProjectTitle;
            existing.ProjectDesc = model.ProjectDesc;
            existing.ProjectCategory = model.ProjectCategory;
            existing.ProjectDate = model.ProjectDate;
            existing.ProjectURL = model.ProjectURL;
            existing.IsActive = model.IsActive;

            if (ProjectImageFile != null && ProjectImageFile.ContentLength > 0)
            {
                var ext = Path.GetExtension(ProjectImageFile.FileName).ToLower();

                if (!string.IsNullOrEmpty(existing.ProjectImage))
                {
                    var oldPath = Path.Combine(Server.MapPath("~/uploads/"), Path.GetFileName(existing.ProjectImage));
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }

                var fileName = Guid.NewGuid().ToString() + ext;
                var savePath = Server.MapPath("~/uploads/");
                if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
                ProjectImageFile.SaveAs(Path.Combine(savePath, fileName));
                existing.ProjectImage = fileName;
            }

            db.SaveChanges();
            TempData["Success"] = "Project updated successfully.";
            return RedirectToAction("Projects", new { skillId = existing.SkillID });
        }

        [HttpPost]
        public ActionResult DeleteProject(int id)
        {
            var project = db.Projects.Find(id);
            if (project == null) return HttpNotFound();
            int skillId = project.SkillID;

            if (!string.IsNullOrEmpty(project.ProjectImage))
            {
                var path = Path.Combine(Server.MapPath("~/uploads/"), Path.GetFileName(project.ProjectImage));
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }

            db.Projects.Remove(project);
            db.SaveChanges();
            TempData["Success"] = "Project deleted.";
            return RedirectToAction("Projects", new { skillId = skillId });
        }
        // Birden fazla görsel yükleme
        [HttpPost]
        public ActionResult AddProjectImages(int projectId, IEnumerable<HttpPostedFileBase> ImageFiles)
        {
            var savePath = Server.MapPath("~/uploads/projects/");
            if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);

            foreach (var file in ImageFiles)
            {
                if (file != null && file.ContentLength > 0)
                {
                    var ext = Path.GetExtension(file.FileName).ToLower();
                    var fileName = Guid.NewGuid().ToString() + ext;
                    file.SaveAs(Path.Combine(savePath, fileName));

                    db.ProjectImages.Add(new ProjectImages
                    {
                        ProjectID = projectId,
                        ImagePath = fileName,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            db.SaveChanges();
            TempData["Success"] = "Images uploaded successfully.";
            return RedirectToAction("ProjectImages", new {projectId= projectId });
        }

        [HttpPost]
        public ActionResult DeleteProjectImage(int id)
        {
            var img = db.ProjectImages.Find(id);
            if (img == null) return HttpNotFound();

            int projectId = img.ProjectID;
            var path = Path.Combine(Server.MapPath("~/uploads/projects/"), img.ImagePath);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

            db.ProjectImages.Remove(img);
            db.SaveChanges();
            return RedirectToAction("ProjectImages", new { projectId = projectId });
        }

        public ActionResult ProjectImages(int projectId)
        {
            var project = db.Projects.Find(projectId);
            if (project == null) return HttpNotFound();

            ViewBag.ProjectID = projectId;
            ViewBag.ProjectTitle = project.ProjectTitle;
            ViewBag.SkillID = project.SkillID;

            var images = db.ProjectImages
                           .Where(i => i.ProjectID == projectId)
                           .OrderByDescending(i => i.CreatedAt)
                           .ToList();
            return View(images);
        }
        public ActionResult Experiences()
        {
            var values = db.Experiences.OrderBy(x=>x.StartDate).ToList();
            return View(values);
        }
        [HttpPost]
        public ActionResult AddExperience(Experiences model)
        {
            if (model.EndDate == null) 
                model.EndDate = null;

            db.Experiences.Add(model);
            db.SaveChanges();
            TempData["Success"] = "Experience added successfully.";
            return RedirectToAction("Experiences");
        }

        [HttpPost]
        public ActionResult UpdateExperience(Experiences model)
        {
            var existing = db.Experiences.Find(model.ID);
            if (existing == null) return HttpNotFound();

            existing.Title = model.Title;
            existing.Company = model.Company;
            existing.Location = model.Location;
            existing.Description = model.Description;
            existing.StartDate = model.StartDate;
            existing.EndDate = model.EndDate;
            db.SaveChanges();
            TempData["Success"] = "Experience updated successfully.";
            return RedirectToAction("Experiences");
        }

        [HttpPost]
        public ActionResult DeleteExperience(int id)
        {
            var experience = db.Experiences.Find(id);
            if (experience == null) return HttpNotFound();


            db.Experiences.Remove(experience);
            db.SaveChanges();
            TempData["Success"] = "Experience deleted.";
            return RedirectToAction("Experiences");
        }

        public ActionResult Educations()
        {
            var values = db.Educations.OrderBy(x => x.StartDate).ToList();
            return View(values);
        }
        public ActionResult AddEducation(Educations model)
        {
            if (model.EndDate == null) 
                model.EndDate = null;

            db.Educations.Add(model);
            db.SaveChanges();
            TempData["Success"] = "Education added successfully.";
            return RedirectToAction("Educations");
        }

        [HttpPost]
        public ActionResult UpdateEducation(Educations model)
        {
            var existing = db.Educations.Find(model.ID);
            if (existing == null) return HttpNotFound();

            existing.School = model.School;
            existing.Department = model.Department;
            existing.Degree = model.Degree;
            existing.GPA = model.GPA;
            existing.StartDate = model.StartDate;
            existing.EndDate = model.EndDate;
            db.SaveChanges();
            TempData["Success"] = "Education updated successfully.";
            return RedirectToAction("Educations");
        }

        [HttpPost]
        public ActionResult DeleteEducation(int id)
        {
            var education = db.Educations.Find(id);
            if (education == null) return HttpNotFound();


            db.Educations.Remove(education);
            db.SaveChanges();
            TempData["Success"] = "Education deleted.";
            return RedirectToAction("Educations");
        }
        public ActionResult Certificates()
        {
            var values = db.Certificates.ToList();
            return View(values);
        }

        [HttpPost]
        public ActionResult AddCertificate(Certificates model)
        {
            model.IsActive = true;
            db.Certificates.Add(model);
            db.SaveChanges();
            TempData["Success"] = "Certificate added successfully.";
            return RedirectToAction("Certificates");
        }

        [HttpPost]
        public ActionResult UpdateCertificate(Certificates model)
        {
            var existing = db.Certificates.Find(model.ID);
            if (existing == null) return HttpNotFound();
            existing.Title = model.Title;
            existing.Issuer = model.Issuer;
            existing.Category = model.Category;
            existing.IconClass = model.IconClass;
            existing.IssueDate = model.IssueDate;
            existing.ExpiryDate = model.ExpiryDate;
            existing.CredentialUrl = model.CredentialUrl;
            existing.CredentialId = model.CredentialId;
            existing.IsActive = model.IsActive;
            db.SaveChanges();
            TempData["Success"] = "Certificate updated successfully.";
            return RedirectToAction("Certificates");
        }

        [HttpPost]
        public ActionResult DeleteCertificate(int id)
        {
            var cert = db.Certificates.Find(id);
            if (cert == null) return HttpNotFound();
            db.Certificates.Remove(cert);
            db.SaveChanges();
            TempData["Success"] = "Certificate deleted.";
            return RedirectToAction("Certificates");
        }
        public ActionResult Interests()
        {
            var values = db.Interests.ToList();
            return View(values);
        }

        [HttpPost]
        public ActionResult AddInterest(Interests model, HttpPostedFileBase ImageFile)
        {
            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                var ext = Path.GetExtension(ImageFile.FileName).ToLower();
                var fileName = Guid.NewGuid().ToString() + ext;
                var savePath = Server.MapPath("~/uploads/");
                if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
                ImageFile.SaveAs(Path.Combine(savePath, fileName));
                model.Image = fileName;
            }
            db.Interests.Add(model);
            db.SaveChanges();
            TempData["Success"] = "Interest added successfully.";
            return RedirectToAction("Interests");
        }

        [HttpPost]
        public ActionResult UpdateInterest(Interests model, HttpPostedFileBase ImageFile)
        {
            var existing = db.Interests.Find(model.ID);
            if (existing == null) return HttpNotFound();
            existing.Title = model.Title;
            existing.Description = model.Description;

            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                if (!string.IsNullOrEmpty(existing.Image))
                {
                    var oldPath = Path.Combine(Server.MapPath("~/uploads/"), Path.GetFileName(existing.Image));
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }
                var ext = Path.GetExtension(ImageFile.FileName).ToLower();
                var fileName = Guid.NewGuid().ToString() + ext;
                var savePath = Server.MapPath("~/uploads/");
                if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
                ImageFile.SaveAs(Path.Combine(savePath, fileName));
                existing.Image = fileName;
            }
            db.SaveChanges();
            TempData["Success"] = "Interest updated successfully.";
            return RedirectToAction("Interests");
        }

        [HttpPost]
        public ActionResult DeleteInterest(int id)
        {
            var interest = db.Interests.Find(id);
            if (interest == null) return HttpNotFound();
            if (!string.IsNullOrEmpty(interest.Image))
            {
                var path = Path.Combine(Server.MapPath("~/uploads/"), Path.GetFileName(interest.Image));
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }
            db.Interests.Remove(interest);
            db.SaveChanges();
            TempData["Success"] = "Interest deleted.";
            return RedirectToAction("Interests");
        }
        public ActionResult Social()
        {
            var values = db.SocialMedia.ToList();
            return View(values);

        }
        [HttpPost]
        public ActionResult AddSocial(SocialMedia model)
        {
            
            db.SocialMedia.Add(model);
            db.SaveChanges();
            TempData["Success"] = "Social link added successfully.";
            return RedirectToAction("Social");
        }
        [HttpPost]
        public ActionResult DeleteSocial(int id)
        {
            var social = db.SocialMedia.Find(id);
            if (social == null) return HttpNotFound();
            db.SocialMedia.Remove(social);
            db.SaveChanges();
            TempData["Success"] = "Social link deleted.";
            return RedirectToAction("Social");
        }
        public ActionResult Contact()
        {
            var c = db.Contact.ToList();
            return View(c);
        }
        [HttpPost]
        public ActionResult DeleteContact(int id)
        {
            var contact = db.Contact.Find(id);
            if (contact == null) return HttpNotFound();
            db.Contact.Remove(contact);
            db.SaveChanges();
            TempData["Success"] = "Contact message deleted.";
            return RedirectToAction("Contact");
        }

        public ActionResult UpdatePassword()
        {
            return View();
        }
        [HttpPost]
        public ActionResult UpdatePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var username = Session["Username"].ToString();
            var user = db.Admin.FirstOrDefault(x => x.Username ==username);

            if (user == null)
            {
                ViewBag.ErrorMessage = "User not found.";
                return View();
            }

            if (user.Password != currentPassword)
            {
                ViewBag.ErrorMessage = "Current password is incorrect.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.ErrorMessage = "New passwords do not match.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                ViewBag.ErrorMessage = "New password must be at least 6 characters.";
                return View();
            }

            user.Password = newPassword;
            db.SaveChanges();
            ViewBag.UpdateSuccess = true;
            return View();
        }
    }
}