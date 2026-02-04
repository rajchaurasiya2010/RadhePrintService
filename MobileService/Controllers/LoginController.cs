using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using MobileService.Models;
using MobileService.Services;
using System.Data;
using MobileService.Service;
using System.Reflection;
using System.IO;
using Newtonsoft.Json;
using System.Configuration;

namespace MobileService.Controllers
{
    public class LoginController : ApiController
    {
        [Route("api/Login/ValidateUser")]
        [HttpPost] //AuthenticateUser
        public IHttpActionResult ValidateUser(Request_Login _login)
        {
            string Request = ""; string Response = "";
            clsAuthenticatedUser_Result _result = new clsAuthenticatedUser_Result();
            Request = JsonConvert.SerializeObject(_login);
            //System.IO.FileStream objfile = new FileStream("C:\\SourceData\\Log.txt", FileMode.OpenOrCreate, FileAccess.Write);
            //StreamWriter sw = new StreamWriter(objfile);
            try
            {
               
                //sw.WriteLine("----------------------Request-----------------------------");
                //string json = Newtonsoft.Json.JsonConvert.SerializeObject(_login);
                //sw.WriteLine(json);
               

                LoginService _service = new LoginService();
                DataTable dt = _service.AuthenticateUser(_login);
                if(dt.Rows.Count > 0)
                {
                    _result.Name = dt.Rows[0]["us_username"].ToString();
                    _result.UserName= dt.Rows[0]["us_Login_id"].ToString();
                    _result.Ip_Address = dt.Rows[0]["us_ip_addr"].ToString();
                    if(dt.Rows[0]["us_machineid"].ToString() !="")
                         _result.MachineId =Convert.ToInt32( dt.Rows[0]["us_machineid"].ToString());
                    _result.MachineName = dt.Rows[0]["MachineName"].ToString();
                    _result.Role = dt.Rows[0]["RoleName"].ToString();
                    if (dt.Rows[0]["RoleId"].ToString() !="")
                         _result.RoleId =Convert.ToInt32( dt.Rows[0]["RoleId"].ToString());
                    _result.App_Mode = ConfigurationManager.AppSettings["App_Mode"].ToString();
                    _result.Status = HttpStatusCode.OK;
                    _result.Message = "SUCCESS";
                  
                }
                else
                {
                    _result.Status = HttpStatusCode.NotFound;
                    _result.Message = "SUCCESS";
                    _result.ErrorText = "Invalid username or password.";
                }
            }
            catch(Exception ex)
            {
                _result.Status = HttpStatusCode.InternalServerError;
                _result.ErrorText = ex.Message;
                _result.Message = "ERROR";

            }
            finally
            {
                Response = JsonConvert.SerializeObject(_result);
                App_Log(Request, Response, _login.UserName, "ValidateUser");
            }
            //string json2 = Newtonsoft.Json.JsonConvert.SerializeObject(_result);
            //sw.WriteLine("----------------------Respone-----------------------------");
            //sw.WriteLine(json2);
            //sw.Flush();
            //sw.Close();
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

        //[Route("api/Login/ChangePin")]
        //[HttpPost] //AuthenticateUser
        //public IHttpActionResult ChangePin(clsLogin _login)
        //{
        //    clsAuthenticatedUser_Result _result = new clsAuthenticatedUser_Result();
        //    //System.IO.FileStream objfile = new FileStream("C:\\SourceData\\Log.txt", FileMode.OpenOrCreate, FileAccess.Write);
        //    //StreamWriter sw = new StreamWriter(objfile);
        //    try
        //    {

        //        //sw.WriteLine("----------------------Request-----------------------------");
        //        //string json = Newtonsoft.Json.JsonConvert.SerializeObject(_login);
        //        //sw.WriteLine(json);


        //        LoginService _service = new LoginService();
        //        DataTable dt = _service.Change_PInNo(_login);

        //           if(dt.Rows[0]["Res"].ToString().ToUpper()=="SUCCESS")
        //                _result.Status = HttpStatusCode.OK;
        //           else
        //                _result.Status = HttpStatusCode.NotFound;

        //            _result.Message = dt.Rows[0]["Res"].ToString().ToUpper();
        //            _result.ErrorText = dt.Rows[0]["Message"].ToString().ToUpper();

        //    }
        //    catch (Exception ex)
        //    {
        //        _result.Status = HttpStatusCode.InternalServerError;
        //        _result.ErrorText = ex.Message;
        //        _result.Message = "ERROR";

        //    }
        //    //string json2 = Newtonsoft.Json.JsonConvert.SerializeObject(_result);
        //    //sw.WriteLine("----------------------Respone-----------------------------");
        //    //sw.WriteLine(json2);
        //    //sw.Flush();
        //    //sw.Close();
        //    return Ok(_result);
        //}
        //[Route("api/Login/Get_Message")]
        //[HttpGet]
        //public IHttpActionResult Get_Message(string message)
        //{

        //    return Ok(message);
        //}

    }
}
