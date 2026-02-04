using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MobileService.Models
{
    public class JobCard
    {
      
        public int jc_no { get; set; }
        public int Jc_id { get; set; }
        public string Customer { get; set; }
        public string JobName { get; set; }
       
        public string TaskName { get; set; }
        public string MachineName { get; set; }
        public string image { get; set; }
        public string DispatchDate { get; set; }
        public string Priority { get; set; }
        public string ProductName { get; set; }
        public string PONO { get; set; }
        public string Jobdate { get; set; }
        public string Branch { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string Remark { get; set; }
        public string Status { get; set; }
        public string JobType { get; set; }
        public string TaskRunningStatus { get; set; }

        public int ? Qty { get; set; }

    }
}