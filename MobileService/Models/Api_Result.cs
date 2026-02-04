using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;

namespace MobileService.Models
{
    public class Api_Result
    {
        public HttpStatusCode Status { get; set; }
        public string Message { get; set; }

        public object Data { get; set; }
    }
}