using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLy_CLBSinhVienCNTT.Models
{
    public class Envent
    {
        public string ActivityID { get; set; }
        public string ActivityName { get; set; }
        public string Description { get; set; }

        public DateTime Time { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }

    }
}