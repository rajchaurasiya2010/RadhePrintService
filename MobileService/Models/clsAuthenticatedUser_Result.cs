using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace MobileService.Models
{
    public class clsAuthenticatedUser_Result
    {
     
        public string Name { get; set; }
        public string UserName { get; set; }
        //public string MobileNo { get; set; }
        //public string Emailid { get; set; }
        public string Role { get; set; }
        public string Ip_Address { get; set; }
        public int MachineId { get; set; }
        public string MachineName { get; set; }
        public int ?  RoleId { get; set; }
        public string Message { get; set; }
        public HttpStatusCode Status { get; set; }
        public string ErrorText { get; set; }
        public string App_Mode { get; set; }
    }
}