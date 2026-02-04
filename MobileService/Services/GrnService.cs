using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using INSTA.DAL;
using MobileService.Models;
using System.Data;

namespace MobileService.Services
{
    public class GrnService
    {
        public int GrnId { get; set; }
        public int GrnNo { get; set; }
        public int VendorId { get; set; }
        public string ChallanNo { get; set; }
        public string GrnDate { get; set; }
        public string Remark { get; set; }
        public string UserName { get; set; }

        public int ProductId { get; set; }
        public string Description { get; set; }
        public int Qty { get; set; }

        public decimal Rate { get; set; }
        public int jc_no { get; set; }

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

        public int INSERT_GRNMAIN()
        {
            DBUtility objDBUtility = new DBUtility();

            if (VendorId != 0)
                objDBUtility.AddParameters("@VendorId", DBUtilDBType.Integer, DBUtilDirection.In, 4, VendorId.ToString());
            if (ChallanNo != null)
                objDBUtility.AddParameters("@ChallanNo", DBUtilDBType.Varchar, DBUtilDirection.In, 50, ChallanNo.ToString());
            if (GrnDate != null)
                objDBUtility.AddParameters("@GrnDate", DBUtilDBType.Varchar, DBUtilDirection.In, 10, GetDateFormat(GrnDate));
            if (Remark != null)
                objDBUtility.AddParameters("@Remark", DBUtilDBType.Varchar, DBUtilDirection.In, 1000, Remark);
            if (UserName != null)
                objDBUtility.AddParameters("@UserName", DBUtilDBType.Varchar, DBUtilDirection.In, 50, UserName);

            DataTable dt= objDBUtility.Execute_StoreProc_DataSet("INSERT_GRNMAIN").Tables[0];
            return Convert.ToInt32(dt.Rows[0]["Id"]);

        }
        public void INSERT_GRNITEMS()
        {
            DBUtility objDBUtility = new DBUtility();

            if (GrnId != 0)
                objDBUtility.AddParameters("@GrnId", DBUtilDBType.Integer, DBUtilDirection.In, 4, GrnId.ToString());
            if (ProductId != 0)
                objDBUtility.AddParameters("@ProductId", DBUtilDBType.Integer, DBUtilDirection.In, 4, ProductId.ToString());
            if (Description != null)
                objDBUtility.AddParameters("@Description", DBUtilDBType.Varchar, DBUtilDirection.In, 1000, Description);
            if (Qty != 0)
                objDBUtility.AddParameters("@Qty", DBUtilDBType.Integer, DBUtilDirection.In, 4, Qty.ToString());
            if (Rate != 0)
                objDBUtility.AddParameters("@Rate", DBUtilDBType.Decimal, DBUtilDirection.In, 4, Rate.ToString());
            if (jc_no != 0)
                objDBUtility.AddParameters("@Jc_no", DBUtilDBType.Integer, DBUtilDirection.In, 4, jc_no.ToString());
            if (UserName != null)
                objDBUtility.AddParameters("@UserName", DBUtilDBType.Varchar, DBUtilDirection.In, 50, UserName);

            objDBUtility.Execute_StoreProc_DataSet("INSERT_GRN_ITEMS");

        }
    }
}