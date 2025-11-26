using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EmployeeMS.Controllers
{
    public class DeveloperController : Controller
    {
        [Authorize(Roles ="Developer")]
        public ActionResult DeveloperDashboard()
        {
            return View();
        }
    }
}