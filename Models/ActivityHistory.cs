using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLy_CLBSinhVienCNTT.Models
{
    public class ActivityHistory
    {
        public string ActivityName { get; set; }
        public DateTime Date { get; set; }
        public string Role { get; set; } // Vai trò: Thành viên, Ban tổ chức...
        public string Status { get; set; } // Trạng thái: Đã tham gia, Vắng có phép...
        public int Point { get; set; } // Điểm rèn luyện hoặc điểm cộng CLB
    }
}