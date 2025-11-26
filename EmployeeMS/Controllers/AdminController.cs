using EmployeeMS.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EmployeeMS.Controllers
{
    public class AdminController : Controller
    {
        DataServices services= new DataServices();  
        // AdminController.cs
       
            [Authorize(Roles = "Admin")]
            public ActionResult AdminDashboard()
            {
            var data = services.GetUsers();
            return View(data);
            }
     


    }
}