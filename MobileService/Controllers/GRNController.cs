using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using MobileService.Models;
using MobileService.Services;
using System.Configuration;
using Newtonsoft.Json;
using System.Data;

namespace MobileService.Controllers
{
    public class GRNController : ApiController
    {
        [Route("api/GRN/Create_Grn")]
        [HttpPost]
        public IHttpActionResult Create_Grn(GrnRequest _Requests)
        {
            //SqlDataAccess.Record_UserAccessDetails(_grn.MobileNo, "JobWorkGRN", "Create_GRN");
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";

            Request = JsonConvert.SerializeObject(_Requests);
            try
            {

                bool res = false;
                GrnService _service = new GrnService();
                _service.VendorId = _Requests.VendorId;
                _service.ChallanNo = _Requests.ChallanNo;
                _service.Remark = _Requests.Remark;
                _service.UserName = _Requests.UserName;
                int GrnId = _service.INSERT_GRNMAIN();
                if(GrnId > 0)
                {
                    foreach (GrnItems _items in _Requests._items)
                    {
                         _service = new GrnService();
                        _service.GrnId = GrnId;
                        _service.ProductId = _items.ProductId;
                        _service.Description = _items.Description;
                        _service.Qty = _items.Qty;
                        _service.Rate = _items.Rate;
                        _service.jc_no = _items.jc_no;
                        _service.INSERT_GRNITEMS();
                    }
                }
                _result.Status = HttpStatusCode.Created;
                _result.Message = "SUCCESS";
                _result.Data = "Details Updated Successfully.";

                // return Ok(_result);

            }
            catch (Exception ex)
            {
                _result.Status = HttpStatusCode.InternalServerError;
                _result.Message = "ERROR";
                _result.Data = ex.Message;

            }
            finally
            {
                Response = JsonConvert.SerializeObject(_result);
                App_Log(Request, Response, _Requests.UserName, "Create_Grn");
            }
            return Ok(_result);
        }

        private void App_Log(string Request, string Response, string UserId, string Type)
        {
            try
            {
                App_Log _log = new App_Log();
                _log.Insert_Log(Request, Response, UserId, Type);
            }
            catch (Exception ex)
            {

            }
        }


    }
}
