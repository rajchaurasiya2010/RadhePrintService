using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using MobileService.Models;
using MobileService.Services;

namespace MobileService.Controllers
{
    public class PrintController : ApiController
    {
        [Route("api/Print/Get_JobCard")]
        [HttpGet]
        public IHttpActionResult Get_JobCard(int Id)
        {
            Api_Result _result = new Api_Result();
            try
            {
                PrintService _service = new PrintService();
                string Path = "";
                //if (Type == "JOBCARD")
                    Path = _service.Generate_JobCard(Id);
                //else
                //    Path = _service.Generate_Report(Id, "OPD");

                _result.Status = HttpStatusCode.Found;
                _result.Message = "SUCCESS";
                _result.Data = Path;

            }
            catch (Exception ex)
            {
                _result.Status = HttpStatusCode.InternalServerError;
                _result.Message = "ERROR";
                _result.Data = ex.Message +"     Inner Exception : "+ex.InnerException.Message;
            }
            return Ok(_result);
        }
    }
}
