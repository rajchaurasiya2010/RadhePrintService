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
    public class PaperController : ApiController
    {
        [Route("api/Paper/GET_PAPERTYPE")]
        [HttpGet]
        public IHttpActionResult GET_PAPERTYPE(string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "GET_PAPERTYPE";


                PaperService _service = new PaperService();
                DataTable dt = _service.GET_PAPER_TYPE();
                List<PaperType> _details = new List<PaperType>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        PaperType _obj = new PaperType();
                        _obj.Id = Convert.ToInt32(dr["Id"]);
                        _obj.Paper_Type = dr["Paper"].ToString();

                        _details.Add(_obj);
                    }


                    _result.Status = HttpStatusCode.Found;
                    _result.Message = "SUCCESS";
                    _result.Data = _details;

                    // return Ok(_result);
                }
                else
                {
                    _result.Status = HttpStatusCode.NoContent;
                    _result.Message = "SUCCESS";
                    _result.Data = _details;
                    // return Ok(_result);
                }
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
                App_Log(Request, Response, UserId, "GET_PAPERTYPE");
            }
            return Ok(_result);
        }
        [Route("api/Paper/GET_GSM")]
        [HttpGet]
        public IHttpActionResult GET_GSM(string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "GET_GSM";


                PaperService _service = new PaperService();
                DataTable dt = _service.GET_PAPER_GSM();
                List<PaperGSM> _details = new List<PaperGSM>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        PaperGSM _obj = new PaperGSM();
                        _obj.Id = Convert.ToInt32(dr["Id"]);
                        _obj.GSM = dr["GSM"].ToString();

                        _details.Add(_obj);
                    }


                    _result.Status = HttpStatusCode.Found;
                    _result.Message = "SUCCESS";
                    _result.Data = _details;

                    // return Ok(_result);
                }
                else
                {
                    _result.Status = HttpStatusCode.NoContent;
                    _result.Message = "SUCCESS";
                    _result.Data = _details;
                    // return Ok(_result);
                }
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
                App_Log(Request, Response, UserId, "GET_GSM");
            }
            return Ok(_result);
        }

        [Route("api/Paper/GET_PAPER_STOCK")]
        [HttpGet]
        public IHttpActionResult GET_PAPER_STOCK(int PaperTyeId, int Gsmid,string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "GET_PAPER_STOCK";


                PaperService _service = new PaperService();
                if (PaperTyeId != 0)
                    _service.PaperId = PaperTyeId;
                if (Gsmid != 0)
                    _service.GsmId = Gsmid;
                DataTable dt = _service.GET_PAPER_STOCK();
                List<PaperStock> _stock = new List<PaperStock>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        PaperStock _obj = new PaperStock();
                        _obj.Id = Convert.ToInt32(dr["Id"]);
                        _obj.Challanno = dr["ChallanNo"].ToString();
                        _obj.Date = dr["Date"].ToString();
                        _obj.Size = dr["Size"].ToString();
                        _obj.PaperType = dr["PaperType"].ToString();
                        _obj.PaperTypeId =Convert.ToInt32( dr["PaperId"].ToString());
                        _obj.GSMId =Convert.ToInt32( dr["GsmId"].ToString());
                        _obj.GSM = dr["GSM"].ToString();
                        _obj.Dealer = dr["Dealer"].ToString();
                        _obj.Bundle =Convert.ToInt32( dr["Budles"]);
                        _obj.TotalSheets =Convert.ToInt32( dr["Total_Sheets"]);
                        _obj.BalanceSheets = Convert.ToInt32(dr["BalanceSheets"]);
                        _stock.Add(_obj);
                    }


                    _result.Status = HttpStatusCode.Found;
                    _result.Message = "SUCCESS";
                    _result.Data = _stock;

                    // return Ok(_result);
                }
                else
                {
                    _result.Status = HttpStatusCode.NoContent;
                    _result.Message = "SUCCESS";
                    _result.Data = _stock;
                    // return Ok(_result);
                }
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
                App_Log(Request, Response, UserId, "GET_PAPER_STOCK");
            }
            return Ok(_result);
        }

        [Route("api/Paper/INSERT_PAPER_CONSUMPTION")]
        [HttpPost]
        public IHttpActionResult INSERT_PAPER_CONSUMPTION(List<Paper_Consumption_Request> _Requests)
        {
            //SqlDataAccess.Record_UserAccessDetails(_grn.MobileNo, "JobWorkGRN", "Create_GRN");
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";

            Request = JsonConvert.SerializeObject(_Requests);
            try
            {
                
                bool res = false;
              

                foreach(Paper_Consumption_Request _paperreq in _Requests)
                {
                    PaperService _service = new PaperService();
                    _service.Paper_ReceiptId = _paperreq.Paper_ReceiptId;
                    _service.Jc_Id = _paperreq.Jc_Id;
                    _service.JobSection = _paperreq.JobSection;
                    _service.Qty = _paperreq.Qty;
                    _service.INSERT_PAPER_CONSUMPTION();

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
                App_Log(Request, Response, _Requests[0].UserName, "INSERT_PAPER_CONSUMPTION");
            }
            return Ok(_result);
        }

        [Route("api/Paper/GET_DEALER")]
        [HttpGet]
        public IHttpActionResult GET_DEALER(string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "GET_DEALER";


                PaperService _service = new PaperService();
                DataTable dt = _service.GET_DEALER();
                List<Vendor> _details = new List<Vendor>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        Vendor _obj = new Vendor();
                        _obj.Id = Convert.ToInt32(dr["Id"]);
                        _obj.Name = dr["Name"].ToString();

                        _details.Add(_obj);
                    }


                    _result.Status = HttpStatusCode.Found;
                    _result.Message = "SUCCESS";
                    _result.Data = _details;

                    // return Ok(_result);
                }
                else
                {
                    _result.Status = HttpStatusCode.NoContent;
                    _result.Message = "SUCCESS";
                    _result.Data = _details;
                    // return Ok(_result);
                }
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
                App_Log(Request, Response, UserId, "GET_DEALER");
            }
            return Ok(_result);
        }


        [Route("api/Paper/GET_PRODUCT")]
        [HttpGet]
        public IHttpActionResult GET_PRODUCT(string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "GET_PRODUCT";


                PaperService _service = new PaperService();
                DataTable dt = _service.GET_PRODUCT();
                List<Product> _details = new List<Product>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        Product _obj = new Product();
                        _obj.Id = Convert.ToInt32(dr["pr_Id"]);
                        _obj.Name = dr["pr_name"].ToString();

                        _details.Add(_obj);
                    }


                    _result.Status = HttpStatusCode.Found;
                    _result.Message = "SUCCESS";
                    _result.Data = _details;

                    // return Ok(_result);
                }
                else
                {
                    _result.Status = HttpStatusCode.NoContent;
                    _result.Message = "SUCCESS";
                    _result.Data = _details;
                    // return Ok(_result);
                }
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
                App_Log(Request, Response, UserId, "GET_PRODUCT");
            }
            return Ok(_result);
        }

        [Route("api/Paper/Paper_Receipt")]
        [HttpPost]
        public IHttpActionResult Paper_Receipt(Paper_Request _Requests)
        {
            //SqlDataAccess.Record_UserAccessDetails(_grn.MobileNo, "JobWorkGRN", "Create_GRN");
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";

            Request = JsonConvert.SerializeObject(_Requests);
            try
            {

                bool res = false;
                PaperService _service = new PaperService();
                _service.Dealer = _Requests.Dealer;
                _service.ChallanNo = _Requests.ChallanNo;
                _service.Remark = _Requests.Remark;
                _service.UserName = _Requests.UserName;
                _service.CustomerId = _Requests.CustomerId;
                _service.Date = _Requests.Date;
                int GrnId = _service.INSERT_PAPER_RECEIPT_MAIN();
                if (GrnId > 0)
                {
                    foreach (Paper_Items _items in _Requests._Items)
                    {
                        _service = new PaperService();
                        _service.InwardId = GrnId;
                        _service.Length = _items.Length;
                        _service.Width   = _items.Width;
                        _service.PaperType = _items.PaperType;
                        _service.GSM = _items.GSM;
                        _service.Bundle = _items.Bundle;
                        _service.TotalSheets = _items.TotalSheets;
                        _service.Jc_Id = _items.jc_Id;
                        _service.UserName = _Requests.UserName;
                        _service.INSERT_PAPER_RECEIPT_ITEMS();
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
                App_Log(Request, Response, _Requests.UserName, "INSERT_PAPER_CONSUMPTION");
            }
            return Ok(_result);
        }

        [Route("api/Paper/GET_JOB")]
        [HttpGet]
        public IHttpActionResult GET_JOB(string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "GET_JOB";


                PaperService _service = new PaperService();
                DataTable dt = _service.GET_JOBNAME();
                List<Job> _details = new List<Job>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        Job _obj = new Job();
                        _obj.jc_id = Convert.ToInt32(dr["jc_id"]);
                        _obj.Job_name = dr["JobName"].ToString();

                        _details.Add(_obj);
                    }


                    _result.Status = HttpStatusCode.Found;
                    _result.Message = "SUCCESS";
                    _result.Data = _details;

                    // return Ok(_result);
                }
                else
                {
                    _result.Status = HttpStatusCode.NoContent;
                    _result.Message = "SUCCESS";
                    _result.Data = _details;
                    // return Ok(_result);
                }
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
                App_Log(Request, Response, UserId, "GET_JOB");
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
