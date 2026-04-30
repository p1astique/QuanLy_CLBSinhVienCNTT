using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLy_CLBSinhVienCNTT.Models
{
    public class MemberAttendance
    {
        public string StudentId { get; set; }
        public string FullName { get; set; }
        public string Status { get; set; } // "Có mặt", "Vắng mặt", "Xin phép"
        public string Note { get; set; }
    }
    public class AttendanceViewModel
    {
        public string EventId { get; set; }
        public string EventName { get; set; }
        public List<MemberAttendance> Members { get; set; }
    }
}