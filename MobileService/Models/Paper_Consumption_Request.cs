using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MobileService.Models
{
    public class Paper_Consumption_Request
    {
        public int Paper_ReceiptId { get; set; }
        public int Jc_Id { get; set; }
        public string JobSection { get; set; }
        public int Qty { get; set; }

        public string UserName { get; set; }
    }
}