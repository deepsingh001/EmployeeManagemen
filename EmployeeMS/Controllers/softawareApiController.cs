using EmployeeMS.Models;
using EmployeeMS.Models.Helper;
using EmployeeMS.Services;
using Microsoft.Ajax.Utilities;
using Swashbuckle.Swagger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.ModelBinding;
using System.Web.Routing;
using System.Xml.Linq;

namespace EmployeeMS.Controllers
{
    [RoutePrefix("api/software")]

    public class softawareApiController : ApiController
    {
        DataServices service = new DataServices();


        [HttpPost]
        [Route("AddUser")]
        public IHttpActionResult AddUser([FromBody] Ragistration model)
        {
            try
            {
                bool success = service.AddUser(model);

                if (success)
                {
                    return Ok("User added successfully.");
                }
                else
                {
                    return BadRequest("Failed to add user.");
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("GetUsers")]
        public IHttpActionResult GetUsers()
        {
            try
            {
                var users = service.GetUsers();

                if (users != null && users.Any())
                {
                    return Ok(users);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    
        //[HttpPost]
        //[Route("EditUser")]
        //public IHttpActionResult EditUser([FromBody] Ragistration model)
        //{
        //   var data = service.ed
        //}
    }
}
