using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using MobileService.Models;
using MobileService.Services;
using MobileService.Service;

namespace MobileService.Controllers
{
    public class PaperStatementController : ApiController
    {
        [Route("api/PaperStatement/Get_PaperStatement")]
        [HttpPost]
        public IHttpActionResult Get_PaperStatement([FromBody] PaperStatement_Filter _Filter)
        {
        
            Sap_Api_Result _result = new Sap_Api_Result();
            try
            {
                SqlDataAccess.Record_UserAccessDetails(_Filter.MobileNo, "PaperStatement", "Get_PaperStatement");
                PaperStatement_Service _service = new PaperStatement_Service();
                DataTable dt = _service.Stock_Statement(_Filter);
                List<PaperStatement_Result> _statementresult = new List<PaperStatement_Result>();
                _statementresult = (from DataRow dr in dt.Rows
                               select new PaperStatement_Result()
                               {
                                   Id = Convert.ToInt32(dr["Id"]),
                                   Paper_Quality = dr["Paper_Quality"].ToString(),
                                   Gsm = dr["Gsm"].ToString(),
                                   Size = dr["Size"].ToString(),
                                   Mill = dr["Mill"].ToString(),
                                   Location = dr["Location"].ToString(),
                                   Receipt =Convert.ToDecimal( dr["Reciept"].ToString()),
                                   Consumption =Convert.ToDecimal( dr["Consumption"].ToString()),
                                   Transfer = Convert.ToDecimal(dr["Transfer"].ToString()),
                                   Opening_Balance = Convert.ToDecimal(dr["OpeningBal"].ToString()),
                                   Balance = Convert.ToDecimal(dr["Balance"].ToString()),
                                   ReelCount = Convert.ToInt32(dr["ReelCount"].ToString()),
                                   ReelCountName = dr["ReelCountName"].ToString(),
                                   ReelNo = dr["ReelNo"].ToString(),
                               }).ToList();
                if (dt.Rows.Count > 0)
                {
                    _result.Status = HttpStatusCode.Found;
                    _result.Message = "SUCCESS";
                    _result.Data = _statementresult;
                    // return Ok(_result);
                }
                else
                {
                    _result.Status = HttpStatusCode.NoContent;
                    _result.Message = "SUCCESS";
                    _result.Data = _statementresult;
                    // return Ok(_result);
                }
            }
            catch (Exception ex)
            {
                _result.Status = HttpStatusCode.InternalServerError;
                _result.Message = "ERROR";
                //_result.Data = nu;

            }
            return Ok(_result);
        }
        [Route("api/PaperStatement/GET_PAPERQUALITY")]
        [HttpGet]
        public IHttpActionResult GET_PAPERQUALITY(string Filter, string MobileNo)
        {

            Sap_Api_Result _result = new Sap_Api_Result();
            try
            {
                SqlDataAccess.Record_UserAccessDetails(MobileNo, "PaperStatement", "GET_PAPERQUALITY");
                PaperStatement_Service _service = new PaperStatement_Service();
                DataTable dt = _service.GET_PAPERQUALITY(Filter);
                List<PaperQuality_Result> _paperquality = new List<PaperQuality_Result>();
                _paperquality = (from DataRow dr in dt.Rows
                                    select new PaperQuality_Result()
                                    {
                                       
                                        PaperQuality = dr["Paper_Quality"].ToString()
                                    }).ToList();
                if (dt.Rows.Count > 0)
                {
                    _result.Status = HttpStatusCode.Found;
                    _result.Message = "SUCCESS";
                    _result.Data = _paperquality;
                    // return Ok(_result);
                }
                else
                {
                    _result.Status = HttpStatusCode.NoContent;
                    _result.Message = "SUCCESS";
                    _result.Data = _paperquality;
                    // return Ok(_result);
                }
            }
            catch (Exception ex)
            {
                _result.Status = HttpStatusCode.InternalServerError;
                _result.Message = "ERROR";
                //_result.Data = nu;

            }
            return Ok(_result);
        }

    }
}
