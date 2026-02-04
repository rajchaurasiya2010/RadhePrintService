using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MobileService.Models
{
    public class TaskDetails
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public int jc_id { get; set; }
        public int ro_id { get; set; }
        public int Machine_Id { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int Qty { get; set; }
        public string UserName { get; set; }
        public string Action_Type { get; set; }
        public string Completion_Type { get; set; }
        public int IsSkiped { get; set; }
        public int Packets { get; set; }
        public int Box { get; set; }
        public string ReadyStatus { get; set; }
        public decimal Packing_Charges { get; set; }
        public List<Form_Qty> _formQty { get; set; }
    }
    public class Form_Qty
    {
        public int Id { get; set; }
        public int Qty { get; set; }

    }
}