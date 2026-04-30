using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLy_CLBSinhVienCNTT.Controllers
{
    public class FacultyController : Controller
    {
        Models.Data.QuanLyCLB_DBEntities db = new Models.Data.QuanLyCLB_DBEntities();
        // GET: Faculty
        public ActionResult Index()
        {
            return View();
        }

        // GET: Faculty/Approval (UC 3: Xét duyệt yêu cầu)
        public ActionResult RequestApproval()
        {
            // 1. Lấy toàn bộ danh sách sự kiện từ DB
            var requests = db.SuKien.ToList();

            // 2. PHẢI CÓ DÒNG NÀY: Chia dữ liệu vào ViewBag để View không bị lỗi null
            ViewBag.Pending = requests.Where(s => s.TrangThai == "Pending").ToList();
            ViewBag.Processed = requests.Where(s => s.TrangThai != "Pending").ToList();

            // 3. Trả về View (không cần truyền Model vì mình dùng ViewBag rồi)
            return View();
        }

        // 2. KHOA DUYỆT (Thông qua)
        [HttpPost]
        public ActionResult ApproveEvent(string id)
        {
            var allEvents = db.SuKien.OrderByDescending(s => s.ThoiGian).ToList();

            // Tách làm 2 nhóm để hiện lên 2 Tab khác nhau
            ViewBag.Pending = allEvents.Where(s => s.TrangThai == "Pending").ToList();
            ViewBag.Processed = allEvents.Where(s => s.TrangThai != "Pending").ToList();

            return View();
        }

        // 3. KHOA TỪ CHỐI (Gỡ bỏ check Session)
        [HttpPost]
        public ActionResult RejectEvent(string id, string lyDo)
        {
            var sk = db.SuKien.Find(id);
            if (sk != null && sk.TrangThai == "Pending")
            {
                sk.TrangThai = "Rejected";
                sk.MoTa += "\n[KHOA TỪ CHỐI]: " + lyDo;
                db.SaveChanges();
                TempData["ErrorMsg"] = "Đã gửi phản hồi từ chối!";
            }
            return RedirectToAction("Approval");
        }

        // Trang duyệt văn bản hành chính
        public ActionResult DocumentApproval()
        {
            // Lấy danh sách văn bản, ưu tiên cái mới gửi và đang chờ duyệt lên đầu
            var list = db.VanBanGiaoTiep
                         .OrderByDescending(v => v.TrangThai == "Chờ duyệt")
                         .ThenByDescending(v => v.NgayGui)
                         .ToList();
            return View(list);
        }

        // Xử lý phản hồi văn bản
        [HttpPost]
        public ActionResult ProcessDocument(string id, string status, string feedback)
        {
            var vb = db.VanBanGiaoTiep.Find(id);
            if (vb != null)
            {
                vb.TrangThai = status; // 'Đã duyệt' hoặc 'Từ chối'
                vb.PhanHoiKhoa = feedback;
                db.SaveChanges();
                TempData["SuccessMsg"] = "Đã gửi phản hồi về cho CLB!";
            }
            return RedirectToAction("DocumentApproval");
        }
    }
}