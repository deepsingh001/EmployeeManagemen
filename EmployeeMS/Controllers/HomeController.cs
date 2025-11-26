using EmployeeMS.Models;
using EmployeeMS.Models.Helper;
using EmployeeMS.Services;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.Services.Description;

namespace EmployeeMS.Controllers
{
    public class HomeController : Controller
    {
        DataServices service = new DataServices();
        Helper AuthHelper = new Helper();
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Login(string Name, string Password)
        {         
            var result = AuthHelper.Authenticate(Name, Password, Response);
            return Json(result);

            //if (admin != null)
            //{
            //    FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
            //        1,
            //        admin.Name,
            //        DateTime.Now,
            //        DateTime.Now.AddMinutes(30),
            //        true,
            //        admin.Designation
            //    );

            //    string encryptedTicket = FormsAuthentication.Encrypt(ticket);
            //    HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
            //    Response.Cookies.Add(cookie);
       
            //    return Json(new
            //    {
            //        success = true,
            //        role = admin.Designation,
            //        name = admin.Name
            //    });
            //}

            //return Json(new
            //{
            //    success = false,
            //    message = "Invalid credentials"
            //});
        }

        [HttpGet]
        public ActionResult Ragistration()
        {
          
            return View();
        }
       
        [HttpPost]
        public JsonResult Ragistration(Ragistration model)
        {
            if (ModelState.IsValid)
            {
                bool isInserted = service.AddUser(model); 
                return Json(new { success = isInserted });
            }

            return Json(new { success = false });
        }


        //[HttpPost]
        //public JsonResult UpdateUserStatus(int id, int status)
        //{
        //    bool success = service.UpdateUserStatus(id, status);
        //    return Json(new { success = success });
        //}

        [HttpPost]
        public JsonResult UpdateUserStatus(int id, int status)
        {          
            var user = service.GetUsers().FirstOrDefault(u => u.Id == id);

            if (user != null)
            {
                bool updated = service.UpdateUserStatus(id, status);

                if (updated)
                {              
                    string statusText = status == 1 ? "Approved" :
                                        status == 2 ? "Suspended" : "Pending";
                    service.SendPasswordToEmail(user.Email, user.FullName, user.Password, statusText);

                    return Json(new { success = true });
                }
            }
            return Json(new { success = false });
        }

        public JsonResult Soft_deleteEmp(int? Id)  
        {
            if (Id != null)
            {
                var data = service.soft_DeleteEmp(Id.Value);
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false });
            }
        }


    }
}