using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MobileService.Models
{
    public class Paper_Request
    {
        public int InwardId { get; set; }
        public int CustomerId { get; set; }
        public string ChallanNo { get; set; }
        public string Date { get; set; }
        public int Dealer { get; set; }
        public string Remark { get; set; }
        public string UserName { get; set; }

        public List<Paper_Items> _Items { get; set; }
    }

    public class Paper_Items
    {
        public decimal Length { get; set; }
        public decimal Width { get; set; }

        public int PaperType { get; set; }
        public int GSM { get; set; }

        public int Bundle { get; set; }
        public int TotalSheets { get; set; }
        public int jc_Id { get; set; }
    }
}