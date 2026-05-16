using MVCPortfolio.Models.Entity;
using System.Collections.Generic;

namespace MVCPortfolio.Models.ViewModels
{
    public class HomeViewModel
    {
        public AboutMe AboutMe { get; set; }
        public Contact Contact { get; set; }
        public List<SocialMedia> SocialMedias { get; set; }
        public List<Educations> Educations { get; set; }
        public List<Experiences> Experiences { get; set; }
        public List<Certificates> Certificates { get; set; }
        public List<Contact> Contacts { get; set; }
    }
}