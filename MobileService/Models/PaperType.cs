using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MobileService.Models
{
    public class PaperType
    {
        public int Id { get; set; }
        public string Paper_Type { get; set; }
    }

    public class PaperGSM
    {
        public int Id { get; set; }
        public string GSM { get; set; }
    }
}