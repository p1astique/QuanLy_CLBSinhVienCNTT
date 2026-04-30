using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace QuanLy_CLBSinhVienCNTT.Models
{
    public class NotificationItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public System.DateTime Date { get; set; }
        public string Type { get; set; }
        public bool IsRead { get; set; }
    }
}