using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using INSTA.DAL;
using MobileService.Models;
namespace MobileService.Services
{
    public class JobService
    {

        public string GetDateFormat(string date)
        {
            string[] arr = new string[3];
            arr[0] = date.Substring(0, 2);
            arr[1] = date.Substring(3, 2);
            arr[2] = date.Substring(6, 4);
            return arr[1] + "/" + arr[0] + "/" + arr[2];
        }
        public string GetDateFormatWithTime(string date)
        {
            string Time = date.Substring(11);
            string date1 = date.Substring(0, 10);

            string[] arr = new string[3];
            arr[0] = date1.Substring(0, 2);
            arr[1] = date1.Substring(3, 2);
            arr[2] = date1.Substring(6, 4);
            date1 = arr[1] + "/" + arr[0] + "/" + arr[2];
            return date1 + " " + Time;
        }

        public DataTable GET_TASK_QUE(int MachineId, int TaskId, int AssigntoQue)
        {
            DBUtility objDBUtility = new DBUtility();
            if (MachineId != 0)
                objDBUtility.AddParameters("@MachineId", DBUtilDBType.Integer, DBUtilDirection.In, 10, MachineId.ToString());
            if (TaskId != 0)
                objDBUtility.AddParameters("@Taskid", DBUtilDBType.Integer, DBUtilDirection.In, 10, TaskId.ToString());
            if (AssigntoQue != 0)
                objDBUtility.AddParameters("@Assign_To_Que", DBUtilDBType.Integer, DBUtilDirection.In, 10, AssigntoQue.ToString());


            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_APP_GET_TASK").Tables[0];
            return dt;
        }
        public void Insert_Update_TaskDetails(TaskDetails _details)
        {
            DBUtility objDBUtility = new DBUtility();
            if (_details.TaskId != 0)
                objDBUtility.AddParameters("@Jc_TaskId ", DBUtilDBType.Integer, DBUtilDirection.In, 10, _details.TaskId.ToString());
            if (_details.jc_id != 0)
                objDBUtility.AddParameters("@Jc_Id ", DBUtilDBType.Integer, DBUtilDirection.In, 10, _details.jc_id.ToString());
            if (_details.ro_id != 0)
                objDBUtility.AddParameters("@ro_id ", DBUtilDBType.Integer, DBUtilDirection.In, 10, _details.ro_id.ToString());
            if (_details.Machine_Id != 0)
                objDBUtility.AddParameters("@MachineId ", DBUtilDBType.Integer, DBUtilDirection.In, 10, _details.Machine_Id.ToString());
            if (_details.StartTime != null)
                objDBUtility.AddParameters("@StartTime ", DBUtilDBType.Varchar, DBUtilDirection.In, 20, GetDateFormatWithTime(_details.StartTime.ToString()));
            if (_details.EndTime != null)
                objDBUtility.AddParameters("@EndTime ", DBUtilDBType.Varchar, DBUtilDirection.In, 20, GetDateFormatWithTime(_details.EndTime.ToString()));

            if (_details.Qty != 0)
                objDBUtility.AddParameters("@Qty ", DBUtilDBType.Integer, DBUtilDirection.In, 10, _details.Qty.ToString());
            if (_details.UserName != null)
                objDBUtility.AddParameters("@UserName ", DBUtilDBType.Varchar, DBUtilDirection.In, 50, _details.UserName.ToString());
            if (_details.Action_Type != null)
                objDBUtility.AddParameters("@ActionType ", DBUtilDBType.Varchar, DBUtilDirection.In, 50, _details.Action_Type.ToString());
            if (_details.Completion_Type != null)
                objDBUtility.AddParameters("@Type ", DBUtilDBType.Varchar, DBUtilDirection.In, 50, _details.Completion_Type.ToString());
            if (_details.IsSkiped != null)
                objDBUtility.AddParameters("@IsSkipped ", DBUtilDBType.Integer, DBUtilDirection.In, 8, _details.IsSkiped.ToString());
            if (_details.Packets != 0)
                objDBUtility.AddParameters("@Packets ", DBUtilDBType.Integer, DBUtilDirection.In, 8, _details.Packets.ToString());
            if (_details.Box != 0)
                objDBUtility.AddParameters("@Box ", DBUtilDBType.Integer, DBUtilDirection.In, 8, _details.Box.ToString());
            if (_details.Packing_Charges != 0)
                objDBUtility.AddParameters("@Packing_Charges ", DBUtilDBType.Integer, DBUtilDirection.In, 8, _details.Packing_Charges.ToString());
            if (_details.ReadyStatus != null)
                objDBUtility.AddParameters("@ReadyStatus ", DBUtilDBType.Varchar, DBUtilDirection.In, 50, _details.ReadyStatus.ToString());
            objDBUtility.Execute_StoreProc("RIA_APP_INSERT_UPDATE_TASkDETAILS");
        }

        public void Update_FormQty(Form_Qty _FormQty)
        {
            DBUtility objDBUtility = new DBUtility();
            if (_FormQty.Id != 0)
                objDBUtility.AddParameters("@Id ", DBUtilDBType.Integer, DBUtilDirection.In, 10, _FormQty.Id.ToString());
            if (_FormQty.Qty != 0)
                objDBUtility.AddParameters("@Qty ", DBUtilDBType.Integer, DBUtilDirection.In, 10, _FormQty.Qty.ToString());
            objDBUtility.Execute_StoreProc("RIA_APP_UPDATE_FORM_QTY");
        }
        public DataTable GET_FORM_DETAILS(int jc_id)
        {
            DBUtility objDBUtility = new DBUtility();
            if (jc_id != 0)
                objDBUtility.AddParameters("@jc_id", DBUtilDBType.Integer, DBUtilDirection.In, 10, jc_id.ToString());
          

            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_APP_GET_FORMDETAILS").Tables[0];
            return dt;
        }
        public DataTable GET_FORM_DETAILS_LAMINATION(int jc_id)
        {
            DBUtility objDBUtility = new DBUtility();
            if (jc_id != 0)
                objDBUtility.AddParameters("@jc_id", DBUtilDBType.Integer, DBUtilDirection.In, 10, jc_id.ToString());


            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_APP_GET_FORMDETAILS_LAMINATION").Tables[0];
            return dt;
        }
        public DataTable GET_STARTED_TASK(int ro_id, int MachineId)
        {
            DBUtility objDBUtility = new DBUtility();
            if (ro_id != 0)
                objDBUtility.AddParameters("@ro_id", DBUtilDBType.Integer, DBUtilDirection.In, 10, ro_id.ToString());
            if (MachineId != 0)
                objDBUtility.AddParameters("@MachineId", DBUtilDBType.Integer, DBUtilDirection.In, 10, MachineId.ToString());


            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_APP_GET_STARTEDTASK").Tables[0];
            return dt;
        }
        public DataTable GET_JOB(string Status, string Type, string DateFrom,string DateTo, string TaskStatus, string SearchText)
        {
            DBUtility objDBUtility = new DBUtility();
            if (Status != null)
                objDBUtility.AddParameters("@Status", DBUtilDBType.Varchar, DBUtilDirection.In, 10, Status);
            if (Type != null)
                objDBUtility.AddParameters("@Type", DBUtilDBType.Varchar, DBUtilDirection.In, 50, Type);
            if (DateFrom != null)
                objDBUtility.AddParameters("@DateFrom", DBUtilDBType.Varchar, DBUtilDirection.In, 10, GetDateFormat(DateFrom));
            if (DateTo != null)
                objDBUtility.AddParameters("@DateTo", DBUtilDBType.Varchar, DBUtilDirection.In, 10, GetDateFormat(DateTo));
            if (TaskStatus != null)
                objDBUtility.AddParameters("@TaskStatus", DBUtilDBType.Varchar, DBUtilDirection.In, 50, TaskStatus);
            if (SearchText != null)
                objDBUtility.AddParameters("@SearchText", DBUtilDBType.Varchar, DBUtilDirection.In, 50, SearchText);
         
            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_APP_JC_Grid").Tables[0];
            return dt;
        }
        public DataTable GET_JOBTASK(int JcId)
        {
            DBUtility objDBUtility = new DBUtility();
            if (JcId != 0)
                objDBUtility.AddParameters("@JCId", DBUtilDBType.Integer, DBUtilDirection.In, 10, JcId.ToString());
          

            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_APP_GET_TASK_FOR_JOB").Tables[0];
            return dt;
        }
        public DataTable GET_TASk_DETAILS(int TaskId)
        {
            DBUtility objDBUtility = new DBUtility();
            if (TaskId != 0)
                objDBUtility.AddParameters("@TaskId", DBUtilDBType.Integer, DBUtilDirection.In, 10, TaskId.ToString());


            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_APP_GET_TASKDETAIL").Tables[0];
            return dt;
        }
        public DataTable GET_PLATEQUE(string Vendor)
        {
            DBUtility objDBUtility = new DBUtility();
            if (Vendor != null)
                objDBUtility.AddParameters("@Vendor", DBUtilDBType.Varchar, DBUtilDirection.In, 10, Vendor.ToString());


            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_GET_PLATEQUE").Tables[0];
            return dt;
        }
        public void INSERT_PLATE_QTY(int jc_id,int qty, string Userid)
        {
            DBUtility objDBUtility = new DBUtility();
            if (jc_id != 0)
                objDBUtility.AddParameters("@jc_id", DBUtilDBType.Integer, DBUtilDirection.In, 10, jc_id.ToString());
            if (qty != 0)
                objDBUtility.AddParameters("@Qty", DBUtilDBType.Integer, DBUtilDirection.In, 10, qty.ToString());
            if (Userid != null)
                objDBUtility.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 50, Userid.ToString());


            objDBUtility.Execute_StoreProc("RIA_INSERT_PLATEQTY");
            
        }
        public DataTable GET_MACHINE()
        {
            DBUtility objDBUtility = new DBUtility();
           
                objDBUtility.AddParameters("@Dep_Id", DBUtilDBType.Integer, DBUtilDirection.In, 10,"10");

            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("EXEC RIA_GET_MACHINES 10").Tables[0];
            return dt;
        }
        public DataTable GET_TASK()
        {
            DBUtility objDBUtility = new DBUtility();
            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("EXEC RIA_GET_TASKS").Tables[0];
            return dt;
        }
        public DataTable SEARCH_JOBCARD_STATUS(string CustType, string DateFrom, string DateTo, string Task, string SearchText, string MachineName)
        {
            DBUtility objDBUtility = new DBUtility();

            if (CustType != null)
                objDBUtility.AddParameters("@Type", DBUtilDBType.Varchar, DBUtilDirection.In, 10, CustType.ToString());
            if (DateFrom != null)
                objDBUtility.AddParameters("@DateFrom", DBUtilDBType.Varchar, DBUtilDirection.In, 10, GetDateFormat(DateFrom));
            if (DateTo != null)
                objDBUtility.AddParameters("@DateTo", DBUtilDBType.Varchar, DBUtilDirection.In, 50, GetDateFormat(DateTo));
            if (Task != null)
                objDBUtility.AddParameters("@TaskStatus", DBUtilDBType.Varchar, DBUtilDirection.In, 500, Task);
            if (SearchText != null)
                objDBUtility.AddParameters("@Searchtext", DBUtilDBType.Varchar, DBUtilDirection.In, 50, SearchText);
            if (MachineName != null)
                objDBUtility.AddParameters("@Machine", DBUtilDBType.Varchar, DBUtilDirection.In, 50, MachineName);

            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_JC_STATUS").Tables[0];
            return dt;
        }
       
    }
}