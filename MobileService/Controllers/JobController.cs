using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using MobileService.Models;
using MobileService.Services;
using System.Configuration;
using Newtonsoft.Json;

namespace MobileService.Controllers
{
    public class JobController : ApiController
    {
        [Route("api/Job/Get_Task_Que")]
        [HttpGet]
        public IHttpActionResult Get_Task_Que(int MachineId, string UserId, int AssignToQue)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "MachineId=" + MachineId.ToString() + ", UserId=" + UserId;
                JobService _service = new JobService();
                DataTable dt = _service.GET_TASK_QUE(MachineId, 0, AssignToQue);
                List<JobDetails> _details = new List<JobDetails>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        JobDetails _obj = new JobDetails();
                        _obj.jc_no = Convert.ToInt32(dr["Jc_no"]);
                        _obj.Jc_id = Convert.ToInt32(dr["Jc_id"]);
                        _obj.ro_id = Convert.ToInt32(dr["ro_id"]);
                        _obj.Machine_Id = Convert.ToInt32(dr["Machine_Id"]);
                        _obj.TaskId = Convert.ToInt32(dr["TaskId"]);
                        _obj.Customer = dr["cu_name"].ToString();
                        _obj.JobName = dr["pr_name"].ToString();
                        _obj.PaperSize = dr["Paper_Size"].ToString();
                        _obj.CutSize = dr["CUtSize"].ToString();
                        _obj.Sheet_Qty = Convert.ToInt32(dr["jc_qty_sheet"]);
                        _obj.PaperGsm = dr["Paper_Gsm"].ToString();
                        _obj.PaperType = dr["Paper_Type"].ToString();
                        _obj.CoverGSM = dr["Cover_Gsm"].ToString();
                        _obj.CoverType = dr["Cover_PaperType"].ToString();
                        _obj.TaskName = dr["ro_name"].ToString();
                        _obj.MachineName = dr["Machine_Name"].ToString();
                        _obj.Qty = Convert.ToInt32(dr["Qty"]);
                        _obj.Is_Task_Started = dr["Is_Task_Started"].ToString();
                        _obj.StartTime = dr["StartTime"].ToString();
                        _obj.DispatchDate = dr["jc_DespatchDate"].ToString();
                        _obj.JobColour = dr["jc_job_color"].ToString();
                        _obj.Task_Instructions = dr["Instructions"].ToString();
                        _obj.Cover_FullSheet_Qty = Convert.ToInt32(dr["Cover_FullSheet_Qty"].ToString());
                        _obj.Paper_FullSheet_Qty = Convert.ToInt32(dr["Qty_Full_Sheet"].ToString());
                        _obj.PlateBy = dr["PlateBy"].ToString();
                        _obj.PaperBy = dr["PaperBy"].ToString();
                        _obj.Cover_Paper_Size = dr["Cover_Paper_Size"].ToString();
                        _obj.Cover_Cut_Size = dr["Cover_Cut_Size"].ToString();
                        _obj.Cover_CutSheet_Qty = dr["Cover_CutSheet_Qty"].ToString();
                        _obj.Lamination = dr["jc_lam_detail"].ToString();
                        _obj.Job_Type = dr["Job_Type"].ToString();
                        _obj.Priority = dr["PriorityType"].ToString();
                        string imgpath = dr["jc_img"].ToString();
                        if (imgpath != "")
                        {
                            imgpath = imgpath.Substring(2);
                            _obj.image = ConfigurationManager.AppSettings["ImagePath"].ToString() + imgpath;
                        }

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
                App_Log(Request, Response, UserId, "Get_Task_Que");
            }


            return Ok(_result);
        }
       
        [Route("api/Job/Get_Task_Details")]
        [HttpGet]
        public IHttpActionResult Get_Task_Details(int MachineId, int TaskId, string UserId, int AssignToQue)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";

            Request = "MachineId=" + MachineId.ToString() + ", UserId=" + UserId;
            try
            {
                JobService _service = new JobService();
                DataTable dt = _service.GET_TASK_QUE(MachineId, TaskId, AssignToQue);
                // List<JobDetails> _details = new List<JobDetails>();
                JobDetails _obj = new JobDetails();
                if (dt.Rows.Count > 0)
                {

                    DataTable dtForms = _service.GET_FORM_DETAILS(Convert.ToInt32(dt.Rows[0]["Jc_id"]));
                    DataTable dtForms_Lamination = _service.GET_FORM_DETAILS_LAMINATION(Convert.ToInt32(dt.Rows[0]["Jc_id"]));

                    _obj.Jc_id = Convert.ToInt32(dt.Rows[0]["Jc_id"]);
                    _obj.jc_no = Convert.ToInt32(dt.Rows[0]["Jc_no"]);
                    _obj.ro_id = Convert.ToInt32(dt.Rows[0]["ro_id"]);
                    _obj.Machine_Id = Convert.ToInt32(dt.Rows[0]["Machine_Id"]);
                    _obj.TaskId = Convert.ToInt32(dt.Rows[0]["TaskId"]);
                    _obj.Customer = dt.Rows[0]["cu_name"].ToString();
                    _obj.JobName = dt.Rows[0]["pr_name"].ToString();
                    _obj.PaperSize = dt.Rows[0]["Paper_Size"].ToString();
                    _obj.CutSize = dt.Rows[0]["CUtSize"].ToString();
                    _obj.Sheet_Qty = Convert.ToInt32(dt.Rows[0]["jc_qty_sheet"]);
                    _obj.PaperGsm = dt.Rows[0]["Paper_Gsm"].ToString();
                    _obj.PaperType = dt.Rows[0]["Paper_Type"].ToString();
                    _obj.CoverGSM = dt.Rows[0]["Cover_Gsm"].ToString();
                    _obj.CoverType = dt.Rows[0]["Cover_PaperType"].ToString();
                    _obj.TaskName = dt.Rows[0]["ro_name"].ToString();
                    _obj.MachineName = dt.Rows[0]["Machine_Name"].ToString();
                    _obj.Qty = Convert.ToInt32(dt.Rows[0]["Qty"]);
                    _obj.Is_Task_Started = dt.Rows[0]["Is_Task_Started"].ToString();
                    _obj.StartTime = dt.Rows[0]["StartTime"].ToString();
                    _obj.DispatchDate = dt.Rows[0]["jc_DespatchDate"].ToString();
                    _obj.JobColour = dt.Rows[0]["jc_job_color"].ToString();
                    _obj.Task_Instructions = dt.Rows[0]["Instructions"].ToString();
                    _obj.Cover_FullSheet_Qty = Convert.ToInt32(dt.Rows[0]["Cover_FullSheet_Qty"].ToString());
                    _obj.Paper_FullSheet_Qty = Convert.ToInt32(dt.Rows[0]["Qty_Full_Sheet"].ToString());
                    _obj.PlateBy = dt.Rows[0]["PlateBy"].ToString();
                    _obj.PaperBy = dt.Rows[0]["PaperBy"].ToString();
                    _obj.Cover_Paper_Size = dt.Rows[0]["Cover_Paper_Size"].ToString();
                    _obj.Cover_Cut_Size = dt.Rows[0]["Cover_Cut_Size"].ToString();
                    _obj.Cover_CutSheet_Qty = dt.Rows[0]["Cover_CutSheet_Qty"].ToString();
                    _obj.Lamination = dt.Rows[0]["jc_lam_detail"].ToString();
                    _obj.Job_Type = dt.Rows[0]["Job_Type"].ToString();
                    _obj.Priority = dt.Rows[0]["PriorityType"].ToString();
                    _obj.PreparedBy= dt.Rows[0]["PreparedBy"].ToString();
                    string imgpath = dt.Rows[0]["jc_img"].ToString();
                    if (imgpath != "")
                    {
                        imgpath = imgpath.Substring(2);
                        _obj.image = ConfigurationManager.AppSettings["ImagePath"].ToString() + imgpath;
                    }

                    List<Form_Details> _lstForms = new List<Form_Details>();
                    List<Lamination_Form_Details> _lstLaminationForms = new List<Lamination_Form_Details>();
                    List<CoverForm_Details> _lstCoverForms = new List<CoverForm_Details>();

                    foreach (DataRow drr in dtForms.Rows)
                        {
                        if (drr["Form_Type"].ToString().ToUpper() == "INNER")
                        {
                            Form_Details _form = new Form_Details();
                            _form.Id = Convert.ToInt32(drr["Id"]);
                            _form.Form = drr["Form"].ToString();
                            _form.Product = drr["Product"].ToString();
                            _form.Qty = Convert.ToInt32(drr["Qty"].ToString());
                            _form.Size = dt.Rows[0]["CUtSize"].ToString();

                            _lstForms.Add(_form);
                        }
                        else
                        {
                            CoverForm_Details _form = new CoverForm_Details();
                            _form.Id = Convert.ToInt32(drr["Id"]);
                            _form.Form = drr["Form"].ToString();
                            _form.Product = drr["Product"].ToString();
                            _form.Qty = Convert.ToInt32(drr["Qty"].ToString());
                            _form.Size = dt.Rows[0]["CUtSize"].ToString();
                            _lstCoverForms.Add(_form);
                        }
                    }
                    foreach (DataRow drr in dtForms_Lamination.Rows)
                    {

                        Lamination_Form_Details _form = new Lamination_Form_Details();
                        _form.Id = Convert.ToInt32(drr["Id"]);
                        _form.Form = drr["Form"].ToString();
                        _form.Form_Count =Convert.ToInt32( drr["Form_Count"]);
                        _form.Qty = Convert.ToInt32(drr["Qty"].ToString());
                        _form.Lamination = drr["Lamination"].ToString();
                        _form.Weight =Convert.ToDecimal( drr["WeightRequired"]);
                        _lstLaminationForms.Add(_form);

                    }


                    _obj.FormDetails = _lstForms;
                    _obj.CoverFormDetails = _lstCoverForms;
                    _obj.Lamination_Form_Details = _lstLaminationForms;
                    _result.Status = HttpStatusCode.Found;
                    _result.Message = "SUCCESS";
                    _result.Data = _obj;
                    // return Ok(_result);
                }
                else
                {
                    _result.Status = HttpStatusCode.NoContent;
                    _result.Message = "SUCCESS";
                    _result.Data = _obj;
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
                App_Log(Request, Response, UserId, "Get_Task_Details");
            }
            return Ok(_result);
        }

        [Route("api/Job/Update_TaskDetails")]
        [HttpPost]
        public IHttpActionResult Update_TaskDetails(TaskDetails _details)
        {
            //SqlDataAccess.Record_UserAccessDetails(_grn.MobileNo, "JobWorkGRN", "Create_GRN");
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";

            Request = JsonConvert.SerializeObject(_details);
            try
            {
                JobService _service = new JobService();
                bool res = false;
                if (_details.Action_Type.ToUpper() == "START TIME")
                {
                    DataTable dt = _service.GET_STARTED_TASK(_details.ro_id, _details.Machine_Id);
                    if (dt.Rows.Count > 0)
                    {
                        _result.Status = HttpStatusCode.Found;
                        _result.Message = "ALREADY EXIST";
                        _result.Data = "Please end already started task then start new task.";
                        res = true;
                    }
                }

                if (res == false)
                {
                    _service.Insert_Update_TaskDetails(_details);
                    List<Form_Qty> _lstFormQty = _details._formQty;
                    if(_lstFormQty != null)
                    {
                        foreach (Form_Qty _formQty in _lstFormQty)
                        {
                            _service.Update_FormQty(_formQty);
                        }
                    }
                    _result.Status = HttpStatusCode.Created;
                    _result.Message = "SUCCESS";
                    _result.Data = "Details Updated Successfully.";
                }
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
                App_Log(Request, Response, _details.UserName, "Update_TaskDetails");
            }
            return Ok(_result);
        }

        [Route("api/Job/Get_Job")]
        [HttpGet]
        public IHttpActionResult Get_Job(string Status, string Type, string DateFrom, string DateTo, string TaskStatus, string SearchText,string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "Status=" + Status + ", Type=" + Type+", DateFron="+DateFrom+", DateTo="+DateTo+", TaskStatus="+TaskStatus+", SearchText="+SearchText;

                
                JobService _service = new JobService();
                DataTable dt = _service.GET_JOB(Status, Type, DateFrom, DateTo, TaskStatus, SearchText);
                List<JobCard> _details = new List<JobCard>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        JobCard _obj = new JobCard();
                        _obj.jc_no = Convert.ToInt32(dr["Jc_no"]);
                        _obj.Jc_id = Convert.ToInt32(dr["Jc_id"]);
                        _obj.Customer = dr["cu_name"].ToString();
                        _obj.JobName = dr["jc_name"].ToString();
                        _obj.TaskName = dr["TaskStatus"].ToString();
                        _obj.MachineName = dr["Machine"].ToString();
                        _obj.DispatchDate = dr["jc_DespatchDate"].ToString();
                        _obj.Priority = dr["PriorityType"].ToString();
                        _obj.ProductName = dr["pr_name"].ToString();
                        _obj.PONO = dr["PO_No"].ToString();
                        _obj.Jobdate= dr["jc_dt"].ToString();
                        _obj.Branch = dr["br_Name"].ToString();
                        _obj.InvoiceNo = dr["jc_inv"].ToString();
                        _obj.InvoiceDate = dr["jc_inv_dt"].ToString();
                        _obj.Remark = dr["jc_remark"].ToString();
                        _obj.Status = dr["jc_Status"].ToString();
                        _obj.JobType = dr["jc_Type"].ToString();
                        _obj.TaskRunningStatus = dr["TaskRunningStatus"].ToString();
                        _obj.Qty = Convert.ToInt32(dr["Qty"]);
                        string imgpath = dr["jc_img"].ToString();
                        if (imgpath != "")
                        {
                            imgpath = imgpath.Substring(2);
                            _obj.image = ConfigurationManager.AppSettings["ImagePath"].ToString() + imgpath;
                        }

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
                App_Log(Request, Response, UserId, "Get_Job");
            }


            return Ok(_result);
        }
        [Route("api/Job/Get_JOB_TASK")]
        [HttpGet]
        public IHttpActionResult Get_JOB_TASK(int JCId, string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "JcId=" + JCId + ", UserId=" + UserId;


                JobService _service = new JobService();
                DataTable dt = _service.GET_JOBTASK(JCId);
                List<JobTask> _details = new List<JobTask>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        JobTask _obj = new JobTask();
                        _obj.Id = Convert.ToInt32(dr["Id"]);
                        _obj.Jc_Id = Convert.ToInt32(dr["Jc_id"]);
                        _obj.TaskName = dr["ro_name"].ToString();
                        _obj.MachineName = dr["Machine_Name"].ToString();
                        _obj.Amount =Convert.ToDecimal(dr["Amount"]);
                        _obj.Instructions = dr["Instructions"].ToString();
                        _obj.Priotity = dr["Prty_Type"].ToString();
                        _obj.Qty =Convert.ToInt32( dr["Qty"]);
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
                App_Log(Request, Response, UserId, "Get_JOB_TASK");
            }
            return Ok(_result);
        }

        [Route("api/Job/Get_JOB_TASKDETAILS")]
        [HttpGet]
        public IHttpActionResult Get_JOB_TASKDETAILS(int Taskid, string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "TaskId=" + Taskid + ", UserId=" + UserId;


                JobService _service = new JobService();
                DataTable dt = _service.GET_TASk_DETAILS(Taskid);
                List<Task_Details> _details = new List<Task_Details>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        Task_Details _obj = new Task_Details();
                        _obj.Id = Convert.ToInt32(dr["Id"]);
                      
                        _obj.StartTime = dr["StartTime"].ToString();
                        _obj.EndTime = dr["EndTime"].ToString();
                        _obj.Qty = Convert.ToInt32(dr["Qty"]);
                        _obj.ProcessedBy = dr["ProcessedBy"].ToString();
                        _obj.EndTime_UpdatedBy = dr["EndTime_UpdatedBy"].ToString();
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
                App_Log(Request, Response, UserId, "Get_JOB_TASKDETAILS");
            }
            return Ok(_result);
        }

        [Route("api/Job/GET_PLATE_QUE")]
        [HttpGet]
        public IHttpActionResult GET_PLATE_QUE(string Role,string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "Role=" + Role ;


                JobService _service = new JobService();
                DataTable dt = _service.GET_PLATEQUE(Role);
                List<JobDetails> _details = new List<JobDetails>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        JobDetails _obj = new JobDetails();
                        _obj.Jc_id = Convert.ToInt32(dr["jc_id"]);
                        _obj.jc_no = Convert.ToInt32(dr["JC_No"]);

                        _obj.Qty = Convert.ToInt32(dr["DeliveredQty"]);
                        _obj.Repeat_Ref_No = dr["RepeatRefNo"].ToString();
                        string imgpath = dr["jc_img"].ToString();
                        if (imgpath != "")
                        {
                            imgpath = imgpath.Substring(2);
                            _obj.image = ConfigurationManager.AppSettings["ImagePath"].ToString() + imgpath;
                        }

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
                App_Log(Request, Response, UserId, "GET_PLATE_QUE");
            }
            return Ok(_result);
        }
        [Route("api/Job/UPDATE_PLATE_QTY")]
        [HttpGet]
        public IHttpActionResult UPDATE_PLATE_QTY(int jc_id, int qty,string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "jc_id=" + jc_id.ToString()+", Qty="+qty+" , UserId="+UserId;


                JobService _service = new JobService();
                _service.INSERT_PLATE_QTY(jc_id,qty,UserId);
              
                    _result.Status = HttpStatusCode.OK;
                    _result.Message = "SUCCESS";
                    _result.Data = "Qty updated successfully !";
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
                App_Log(Request, Response, UserId, "UPDATE_PLATE_QTY");
            }
            return Ok(_result);
        }

        [Route("api/Job/GET_MACHINE")]
        [HttpGet]
        public IHttpActionResult GET_MACHINE(string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "GET_MACHINE";


                JobService _service = new JobService();
                DataTable dt = _service.GET_MACHINE();
                List<Machine> _details = new List<Machine>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        Machine _obj=new Machine();
                        _obj.Id = Convert.ToInt32(dr["Id"]);
                        _obj.Name = dr["Machine_Name"].ToString();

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
                App_Log(Request, Response, UserId, "GET_MACHINE");
            }
            return Ok(_result);
        }
        [Route("api/Job/GET_TASK")]
        [HttpGet]
        public IHttpActionResult GET_TASK(string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "GET_MACHINE";


                JobService _service = new JobService();
                DataTable dt = _service.GET_TASK();
                List<string> _details = new List<string>();
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        _details.Add(dr["ro_name"].ToString());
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
                App_Log(Request, Response, UserId, "GET_TASK");
            }
            return Ok(_result);
        }

        [Route("api/Job/Get_Job_Status")]
        [HttpGet]
        public IHttpActionResult Get_Job_Status(string CustType,  string DateFrom, string DateTo, string Task, string SearchText, string MachineName, string UserId)
        {
            Api_Result _result = new Api_Result();
            string Request = ""; string Response = "";
            try
            {
                Request = "Status=" + CustType + ", DateFron=" + DateFrom + ", DateTo=" + DateTo + ", Task=" + Task + ", SearchText=" + SearchText + ", MachineName=" + MachineName;


                JobService _service = new JobService();
                DataTable dt = _service.SEARCH_JOBCARD_STATUS(CustType, DateFrom, DateTo, Task, SearchText, MachineName);
                List<JobCard> _details = new List<JobCard>();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        JobCard _obj = new JobCard();
                        _obj.jc_no = Convert.ToInt32(dr["jc_no"]);
                        _obj.Jc_id = Convert.ToInt32(dr["jc_id"]);
                        _obj.Customer = dr["cu_name"].ToString();
                        _obj.JobName = dr["jc_name"].ToString();
                        _obj.TaskName = dr["TaskStatus"].ToString();
                        _obj.MachineName = dr["Machine"].ToString();
                        _obj.DispatchDate = dr["jc_DespatchDate"].ToString();
                      
                        _obj.ProductName = dr["pr_name"].ToString();
                        _obj.PONO = dr["po_no"].ToString();
                        _obj.Jobdate = dr["jc_dt"].ToString();
                        _obj.Branch = dr["br_name"].ToString();
                   
                        _obj.Status = dr["TaskStatus"].ToString();
                        _obj.JobType = dr["jc_Type"].ToString();
                        _obj.TaskRunningStatus = dr["TaskrunningStatus"].ToString();
                        string imgpath = dr["jc_img"].ToString();
                        if (imgpath != "")
                        {
                            imgpath = imgpath.Substring(2);
                            _obj.image = ConfigurationManager.AppSettings["ImagePath"].ToString() + imgpath;
                        }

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
                App_Log(Request, Response, UserId, "Get_Job");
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
