using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using INSTA.DAL;
using MobileService.Models;
using System.Data;
namespace MobileService.Services
{
    public class PaperService
    {
        public int PaperId { get; set; }
        public int GsmId { get; set; }
        public int Jc_Id { get; set; }

        public int InwardId { get; set; }
        public int CustomerId { get; set; }
        public string ChallanNo { get; set; }
        public string Date { get; set; }
        public int Dealer { get; set; }
        public string Remark { get; set; }
        public string UserName { get; set; }

        public decimal Length { get; set; }
        public decimal Width { get; set; }

        public int PaperType { get; set; }
        public int GSM { get; set; }

        public int Bundle { get; set; }
        public int TotalSheets { get; set; }

        public int Paper_ReceiptId { get; set; }
        public int Qty { get; set; }
        public string JobSection { get; set; }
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
        public DataTable GET_PAPER_TYPE()
        {
            DBUtility objDBUtility = new DBUtility();
          
            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_GET_PAPERTYPE").Tables[0];
            return dt;
        }
        public DataTable GET_PAPER_GSM()
        {
            DBUtility objDBUtility = new DBUtility();

            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_GET_GSM").Tables[0];
            return dt;
        }
        public DataTable GET_PAPER_STOCK()
        {
            DBUtility objDBUtility = new DBUtility();
            
            if (PaperId != 0)
                objDBUtility.AddParameters("@PaperId", DBUtilDBType.Integer, DBUtilDirection.In, 4, PaperId.ToString());
            if (GsmId != 0)
                objDBUtility.AddParameters("@Gsm", DBUtilDBType.Integer, DBUtilDirection.In, 4, GsmId.ToString());
            if (Jc_Id != 0)
                objDBUtility.AddParameters("@Jc_Id", DBUtilDBType.Integer, DBUtilDirection.In, 4, Jc_Id.ToString());

            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_GET_PAPER_STOCK").Tables[0];
            return dt;
        }
        public void INSERT_PAPER_CONSUMPTION()
        {
            DBUtility objDBUtility = new DBUtility();

            if (Paper_ReceiptId != 0)
                objDBUtility.AddParameters("@PaperId", DBUtilDBType.Integer, DBUtilDirection.In, 4, PaperId.ToString());
            if (Jc_Id != 0)
                objDBUtility.AddParameters("@Jc_Id", DBUtilDBType.Integer, DBUtilDirection.In, 4, Jc_Id.ToString());
            if (JobSection != null)
                objDBUtility.AddParameters("@Type", DBUtilDBType.Varchar, DBUtilDirection.In,50, JobSection.ToString());
            if (Qty != 0)
                objDBUtility.AddParameters("@Qty", DBUtilDBType.Integer, DBUtilDirection.In, 4, Qty.ToString());

            objDBUtility.Execute_StoreProc_DataSet("RIA_INSERT_PAPER_ALLOCATION");
          
        }
        public DataTable GET_DEALER()
        {
            DBUtility objDBUtility = new DBUtility();

            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_GET_DEALER").Tables[0];
            return dt;
        }

        public DataTable GET_PRODUCT()
        {
            DBUtility objDBUtility = new DBUtility();

            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_GET_PRODUCTS").Tables[0];
            return dt;
        }

        public int INSERT_PAPER_RECEIPT_MAIN()
        {
            DBUtility objDBUtility = new DBUtility();

            if (CustomerId != 0)
                objDBUtility.AddParameters("@CustomerId", DBUtilDBType.Integer, DBUtilDirection.In, 4, CustomerId.ToString());
            if (ChallanNo != null)
                objDBUtility.AddParameters("@ChallanNo", DBUtilDBType.Varchar, DBUtilDirection.In, 50, ChallanNo.ToString());
            if (Date != null)
                objDBUtility.AddParameters("@Date", DBUtilDBType.Varchar, DBUtilDirection.In, 50, GetDateFormat(Date));
            if (Dealer != 0)
                objDBUtility.AddParameters("@Dealer", DBUtilDBType.Integer, DBUtilDirection.In, 4, Dealer.ToString());
            if (Remark != null)
                objDBUtility.AddParameters("@Remark", DBUtilDBType.Varchar, DBUtilDirection.In, 1000, Remark.ToString());
            if (UserName != null)
                objDBUtility.AddParameters("@UserName", DBUtilDBType.Varchar, DBUtilDirection.In, 50, UserName.ToString());
           

            DataTable dt= objDBUtility.Execute_StoreProc_DataSet("INSERT_PAPERMAIN").Tables[1];
            return Convert.ToInt32(dt.Rows[0]["Id"]);

        }
        public void INSERT_PAPER_RECEIPT_ITEMS()
        {
            DBUtility objDBUtility = new DBUtility();

            if (InwardId != 0)
                objDBUtility.AddParameters("@Inwardid", DBUtilDBType.Integer, DBUtilDirection.In, 4, InwardId.ToString());
            if (Length != 0)
                objDBUtility.AddParameters("@Length", DBUtilDBType.Decimal, DBUtilDirection.In, 4, Length.ToString());
            if (Width != 0)
                objDBUtility.AddParameters("@Width", DBUtilDBType.Decimal, DBUtilDirection.In, 4, Width.ToString());
            if (PaperType != 0)
                objDBUtility.AddParameters("@PaperType", DBUtilDBType.Integer, DBUtilDirection.In, 4, PaperType.ToString());
            if (GSM != 0)
                objDBUtility.AddParameters("@GSM", DBUtilDBType.Integer, DBUtilDirection.In, 4, GsmId.ToString());
            if (Bundle != 0)
                objDBUtility.AddParameters("@Bundle", DBUtilDBType.Integer, DBUtilDirection.In, 4, Bundle.ToString());
            if (TotalSheets != 0)
                objDBUtility.AddParameters("@TotalSheets", DBUtilDBType.Integer, DBUtilDirection.In, 4, TotalSheets.ToString());
            if (Jc_Id != 0)
                objDBUtility.AddParameters("@jc_id", DBUtilDBType.Integer, DBUtilDirection.In, 4, Jc_Id.ToString());
            if (UserName != null)
                objDBUtility.AddParameters("@UserName", DBUtilDBType.Varchar, DBUtilDirection.In, 50, UserName.ToString());


             objDBUtility.Execute_StoreProc_DataSet("INSERT_PAPER_RECEIPT_ITEMS");

        }
        public DataTable GET_JOBNAME()
        {
            DBUtility objDBUtility = new DBUtility();

            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("RIA_GET_JOBNAME").Tables[0];
            return dt;
        }
    }
}