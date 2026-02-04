using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MobileService.Models
{
    public class PaperStock
    {
        public int Id { get; set; }
        public string Challanno { get; set; }
        public string Date { get; set; }
        public string Size { get; set; }
        public string PaperType { get; set; }
        public int PaperTypeId { get; set; }
        public int GSMId { get; set; }
        public string GSM { get; set; }
        public string Dealer { get; set; }
        public int Bundle { get; set; }
        public int TotalSheets { get; set; }
        public int BalanceSheets { get; set; }
       
    }
}