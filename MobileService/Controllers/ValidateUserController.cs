using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using MobileService.Models;
using MobileService.Service;

namespace MobileService.Controllers
{
    public class ValidateUserController : ApiController
    {
        [Route("api/ValidateUser/Login")]
        [HttpPost]
        public IHttpActionResult Login(Validate_Request _validateuser)
        {
            SqlDataAccess.Record_UserAccessDetails(_validateuser.mobile_number, "Login", "Login");
            SqlDataAccess _sqlDataAccess = new SqlDataAccess();
            ValidateUser_Result _user = _sqlDataAccess.ANDROID_CHECKVALIDUSER(_validateuser);
            return Ok(_user);
        }

        [Route("api/ValidateUser/Authorization")]
        [HttpGet]
        public IHttpActionResult Authorization(string MobileNo)
        {
            SqlDataAccess.Record_UserAccessDetails(MobileNo, "Login", "Authorization");
            SqlDataAccess _sqlDataAccess = new SqlDataAccess();
            Sap_Api_Result _result = _sqlDataAccess.ANDROID_AuthorizeUser(MobileNo);
            return Ok(_result);
        }
    }
}
