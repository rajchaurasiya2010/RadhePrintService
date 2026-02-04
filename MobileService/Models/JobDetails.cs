using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MobileService.Models
{
    public class JobDetails
    {
        public int TaskId { get; set; }
        public int jc_no { get; set; }
        public int Jc_id { get; set; }
        public int ro_id { get; set; }
        public int Machine_Id { get; set; }
        public string Customer { get; set; }
        public string JobName { get; set; }
        public string PaperSize { get; set; }
        public string CutSize { get; set; }
        public int? Sheet_Qty { get; set; }
        public string PaperGsm { get; set; }
        public string PaperType { get; set; }
        public string CoverGSM { get; set; }
        public string CoverType { get; set; }
        public string TaskName { get; set; }
        public string MachineName { get; set; }
        public int? Qty { get; set; }
        public string image { get; set; }
        public string Is_Task_Started { get; set; }
        public string StartTime { get; set; }
        public string DispatchDate { get; set; }
        public string JobColour { get; set; }
        public string Task_Instructions { get; set; }
        public int? Cover_FullSheet_Qty { get; set; }
        public int? Paper_FullSheet_Qty { get; set; }
        public string PlateBy { get; set; }
        public string PaperBy { get; set; }
        public string Cover_Paper_Size { get; set; }
        public string Cover_Cut_Size { get; set; }
        public string Cover_CutSheet_Qty { get; set; }
        public string Job_Type { get; set; }
        public string Lamination { get; set; }
        public string Priority { get; set; }
        public string Repeat_Ref_No { get; set; }
        public string PreparedBy { get; set; }

        public List<Form_Details> FormDetails { get; set; }
        public List<Lamination_Form_Details> Lamination_Form_Details { get; set; }
        public List<CoverForm_Details> CoverFormDetails { get; set; }

    }

    public class Form_Details
    {
        public int Id { get; set; }
        public string Product { get; set; }
        public string Form { get; set; }
        public string Size { get; set; }
        public int Qty { get; set; }
   
    }
    public class Lamination_Form_Details
    {
        public int Id { get; set; }
        public string Form { get; set; }
        public int Form_Count { get; set; }
        public int Qty { get; set; }
        public string Lamination { get; set; }
        public decimal Weight { get; set; }

    }
    public class CoverForm_Details
    {
        public int Id { get; set; }
        public string Product { get; set; }
        public string Form { get; set; }
        public string Size { get; set; }
        public int Qty { get; set; }

    }
}