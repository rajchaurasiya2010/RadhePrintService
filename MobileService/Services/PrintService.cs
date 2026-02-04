using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;
using System.Collections;
using System.Data;
using INSTA.DAL;
using System.Net;
using System.IO;

namespace MobileService.Services
{
    public class PrintService
    {
        

        public string Generate_JobCard(int JCID)
        {
           
            DBUtility objDBUtility = new DBUtility();
            objDBUtility.AddParameters("@jc_id", DBUtilDBType.Integer, DBUtilDirection.In, 10, JCID.ToString());
            DataTable dt = objDBUtility.Execute_StoreProc_DataSet("MIS_JC").Tables[0];
            string bindingDet = dt.Rows[0]["jc_fabrication"].ToString();

            DBUtility objDBUtility2 = new DBUtility();
            objDBUtility2.AddParameters("@jc_id", DBUtilDBType.Integer, DBUtilDirection.In, 10, JCID.ToString());
            DataTable dttask = objDBUtility2.Execute_StoreProc_DataSet("RIA_REPORT_TASK").Tables[0];

            DBUtility objDBUtility3 = new DBUtility();
            objDBUtility3.AddParameters("@jc_id", DBUtilDBType.Integer, DBUtilDirection.In, 10, JCID.ToString());
            DataTable dtForms = objDBUtility3.Execute_StoreProc_DataSet("RIA_REPORT_JC_FORMS").Tables[0];

            string pdfFile = ConfigurationManager.AppSettings["JobCardPath"].ToString()+dt.Rows[0]["jc_no"].ToString()+".pdf";
            string pdfFile2 = ConfigurationManager.AppSettings["ImagePath"].ToString()+ "/JobCard/" + dt.Rows[0]["jc_no"].ToString() + ".pdf";

            dt.Columns.Add("Center_Pinning");
            dt.Columns.Add("Folding");
            dt.Columns.Add("Punching");
            dt.Columns.Add("Cut_To_Sheet");
            dt.Columns.Add("Paper_Binding");
            dt.Columns.Add("Full_Sheet");

            string[] bindingDet_arr = bindingDet.Split(',');
           

            if (bindingDet_arr.Contains("CP"))
                dt.Rows[0]["Center_Pinning"] = "Y";
            else
                dt.Rows[0]["Center_Pinning"] = "N";

            if (bindingDet_arr.Contains("F"))
                dt.Rows[0]["Folding"] = "Y";
            else
                dt.Rows[0]["Folding"] = "N";

            if (bindingDet_arr.Contains("P"))
                dt.Rows[0]["Punching"] = "Y";
            else
                dt.Rows[0]["Punching"] = "N";

            if (bindingDet_arr.Contains("CTS"))
                dt.Rows[0]["Cut_To_Sheet"] = "Y";
            else
                dt.Rows[0]["Cut_To_Sheet"] = "N";

            if (bindingDet_arr.Contains("PB"))
                dt.Rows[0]["Paper_Binding"] = "Y";
            else
                dt.Rows[0]["Paper_Binding"] = "N";

            if (bindingDet_arr.Contains("FS"))
                dt.Rows[0]["Full_Sheet"] = "Y";
            else
                dt.Rows[0]["Full_Sheet"] = "N";



            AddImageColumn(dt, "co_logo_path");
            for (int index = 0; index < dt.Rows.Count; index++)
            {
                if (dt.Rows[index]["co_logo"].ToString() != "")
                {
                    string LogoImg = dt.Rows[index]["co_logo"].ToString();
                    LogoImg = LogoImg.Remove(0, 2);
                    string CompanyLogoPath = ConfigurationManager.AppSettings["CompanyLogo"].ToString() + LogoImg;
                    if (File.Exists(CompanyLogoPath))
                    {
                      
                      //  CompanyLogoPath = CompanyLogoPath + dt.Rows[index]["co_logo"].ToString();
                        LoadImage(dt.Rows[index], "co_logo_path", CompanyLogoPath);
                    }
                    else
                    {
                        LoadImage(dt.Rows[index], "co_logo_path", "http://artpac.in/img/icons/no_img.png");
                    }
                }
                else
                {
                    LoadImage(dt.Rows[index], "co_logo_path", "http://artpac.in/img/icons/no_img.png");
                }
            }


            AddImageColumn(dt, "jc_img_path");
            if (dt.Rows[0]["jc_img"].ToString() != "")
            {
                string JobImage = dt.Rows[0]["jc_img"].ToString();

                // JobImage = "http://localhost:7500/Sales_v2" + JobImage;
                JobImage = ConfigurationManager.AppSettings["CompanyLogo"].ToString() + "Sales_v2" + JobImage;
                LoadImage(dt.Rows[0], "jc_img_path", JobImage);
            }
           

            ReportDocument reportdoc = new ReportDocument();
            reportdoc.Load(ConfigurationManager.AppSettings["ReportPath"].ToString());
            reportdoc.SetDataSource(dt);

            reportdoc.Subreports["TaskDetails"].SetDataSource(dttask);
            reportdoc.Subreports["Forms"].SetDataSource(dtForms);

            reportdoc.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFile);
            return pdfFile2;
            //CrystalReportViewer1.DisplayGroupTree = false;

            //CrystalReportViewer1.RefreshReport();
            //reportdoc.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "MIS_JC"); //To Directly Show Print Preview In PDF Format
        }

        private void AddImageColumn(DataTable objDataTable, string strFieldName)
        {
            try
            {
                DataColumn objDataColumn = new DataColumn(strFieldName, Type.GetType("System.Byte[]"));
                objDataTable.Columns.Add(objDataColumn);
            }
            catch (Exception ex)
            {
              
            }
        }
        private void LoadImage(DataRow objDataRow, string strImageField, string FilePath)
        {
            try
            {
                var webClient = new WebClient();
                byte[] imageBytes = webClient.DownloadData(FilePath);
                objDataRow[strImageField] = imageBytes;
            }
            catch (Exception ex)
            {
                
            }
        }

    }
}