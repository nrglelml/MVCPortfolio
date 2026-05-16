using MVCPortfolio.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace MVCPortfolio
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            GlobalFilters.Filters.Add(new AuthorizeAttribute());
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            SeedAdmin();
        }
        private void SeedAdmin()
        {
            try
            {
                using (var db = new DBPortfolioEntities())
                {
                    if (!db.Admin.Any())
                    {
                        db.Admin.Add(new Admin
                        {
                            Username = "nurgul",
                            Password = "admin"
                        });
                        db.SaveChanges();
                    }
                }
            }
            catch { }
        }
    }
}
