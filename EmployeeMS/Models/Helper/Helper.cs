using EmployeeMS.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;

namespace EmployeeMS.Models.Helper
{
    public class Helper
    {
        private readonly DataServices service;

        public Helper()
        {
            service = new DataServices(); // or inject via constructor
        }

        public object Authenticate(string name, string password, HttpResponseBase response)
        {
            Admin admin = service.GetAdminByCredentials(name, password);

            if (admin != null)
            {
                FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                    1,
                    admin.Name,
                    DateTime.Now,
                    DateTime.Now.AddMinutes(30),
                    true,
                    admin.Designation
                );

                string encryptedTicket = FormsAuthentication.Encrypt(ticket);
                HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                response.Cookies.Add(cookie);

                return new
                {
                    success = true,
                    role = admin.Designation,
                    name = admin.Name
                };
            }
            return new
            {
                success = false,
                message = "Invalid credentials"
            };
        } 
    }
}