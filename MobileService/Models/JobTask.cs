using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MobileService.Models
{
    public class JobTask
    {
        public int Id { get; set; }
        public int Jc_Id { get; set; }
        public string TaskName { get; set; }
        public string MachineName { get; set; }
        public decimal? Amount { get; set; }
        public string Instructions { get; set; }
        public string Priotity { get; set; }
        public int? Qty { get; set; }
    }

    public class Task_Details
    {   
        public int Id { get; set; }
       
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ProcessedBy { get; set; }
        public string EndTime_UpdatedBy { get; set; }
        public int? Qty { get; set; }
    }

}