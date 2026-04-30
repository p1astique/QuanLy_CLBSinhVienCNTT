using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLy_CLBSinhVienCNTT.Models
{
    public class RequestDocument
    {
        public string RequestId { get; set; }
        public string ClubName { get; set; }
        public string RequestType { get; set; } // Loại yêu cầu (Lập CLB, Tổ chức sự kiện...)
        public string Content { get; set; }     // Nội dung văn bản BCN trình lên

        // Phần dành cho Khoa CNTT (Văn bản phản hồi)
        public string Status { get; set; }      // Trạng thái: Pending, Approved, Rejected
        public string ResponseText { get; set; } // Nội dung văn bản Khoa trả lời
    }
}