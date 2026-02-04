using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MobileService.Models
{
    public class GrnRequest
    {
        public int GrnId { get; set; }
        public int GrnNo { get; set; }
        public int VendorId { get; set; }
        public string ChallanNo { get; set; }
        public string GrnDate { get; set; }
        public string Remark { get; set; }
        public string UserName { get; set; }
        public List<GrnItems> _items { get; set; }
    }

    public class GrnItems {
        public int ProductId { get; set; }
        public string Description { get; set; }
        public int Qty { get; set; }

        public decimal Rate { get; set; }
        public int jc_no { get; set; }

    }
}