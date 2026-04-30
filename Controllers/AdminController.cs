using QuanLy_CLBSinhVienCNTT.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace QuanLy_CLBSinhVienCNTT.Controllers
{
    public class AdminController : Controller
    {
        QuanLyCLB_DBEntities db = new QuanLyCLB_DBEntities();
        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }

        // GET: Admin/Dashboard (Trang chủ của Admin)
        [HttpGet]
        public ActionResult Dashboard()
        {
            // Chặn người lạ, chỉ Admin mới được vào
            if (Session["Role"]?.ToString() != "Admin") return RedirectToAction("Login", "Account");

            // 1. Thống kê tổng quan (Các con số trên cùng)
            ViewBag.TotalAccounts = db.TaiKhoan.Count();
            ViewBag.TotalBCN = db.ThanhVienBanChuNhiem.Count();
            ViewBag.TotalLogs = db.NhatKyHeThong.Count();

            // 2. Dữ liệu cho BIỂU ĐỒ (Chart.js)
            // - Biểu đồ tròn: Trạng thái tài khoản
            ViewBag.ActiveAccounts = db.TaiKhoan.Count(t => t.TrangThai == "Active");
            ViewBag.LockedAccounts = db.TaiKhoan.Count(t => t.TrangThai != "Active");

            // 3. Dữ liệu Preview (Hiển thị bảng nhỏ)
            // Lấy 6 hoạt động mới nhất trong hệ thống
            ViewBag.RecentLogs = db.NhatKyHeThong.OrderByDescending(l => l.Thoigiang).Take(6).ToList();

            return View();
        }

        // 1. DANH SÁCH TÀI KHOẢN
        public ActionResult AccountManagement()
        {
            // Chặn người lạ
            if (Session["Role"]?.ToString() != "Admin") return RedirectToAction("Login", "Account");

            // QUAN TRỌNG: Lấy danh sách BCN từ Database nhét vào ViewBag để truyền sang View
            ViewBag.ListBCN = db.ThanhVienBanChuNhiem.ToList();

            // Lấy danh sách tài khoản hiện có để in ra bảng
            var accounts = db.TaiKhoan.OrderByDescending(t => t.MaTK).ToList();

            return View(accounts);
        }

        private void AuditLog(string hanhDong)
        {
            var nk = new NhatKyHeThong();
            nk.MaNK = Guid.NewGuid().ToString().Substring(0, 8);
            nk.HoatDong = hanhDong;
            nk.Thoigiang = DateTime.Now;

            db.NhatKyHeThong.Add(nk);
            db.SaveChanges();
        }

        // 2. TẠO TÀI KHOẢN MỚI (Thường cho Ban Chủ Nhiệm)
        [HttpPost]
        public ActionResult CreateAccount(string username, string password, string MaTKBCN, string TrangThai)
        {
            try
            {
                // 1. Kiểm tra xem tên đăng nhập đã tồn tại chưa
                var check = db.TaiKhoan.FirstOrDefault(t => t.TenDangNhap == username);
                if (check != null)
                {
                    TempData["ErrorMsg"] = "Tên đăng nhập đã tồn tại!";
                    return RedirectToAction("AccountManagement");
                }

                var tk = new QuanLy_CLBSinhVienCNTT.Models.Data.TaiKhoan();

                tk.MaTK = "TK" + DateTime.Now.ToString("yyMMddHHmmss");
                tk.TenDangNhap = username;
                tk.MatKhau = password;
                tk.TrangThai = TrangThai ?? "Active";

                tk.MaTKBCN = string.IsNullOrEmpty(MaTKBCN) ? null : MaTKBCN;

                tk.PhanQuyen = null;

                // 3. Lưu vào Database
                db.TaiKhoan.Add(tk);
                db.SaveChanges();

                TempData["SuccessMsg"] = "Đã cấp tài khoản thành công!";
            }
            catch (Exception ex)
            {
                // Nếu có lỗi (trùng mã, sai kiểu dữ liệu...) nó sẽ nhảy vào đây
                TempData["ErrorMsg"] = "Lỗi hệ thống: " + ex.Message;
            }

            return RedirectToAction("AccountManagement");
        }
        [HttpPost]
        public ActionResult AssignRole(string MaTK, string RoleType, string MaTKBCN)
        {
            var tk = db.TaiKhoan.Find(MaTK);
            if (tk != null)
            {
                if (RoleType == "Manager")
                {
                    tk.MaTKBCN = MaTKBCN;
                    tk.PhanQuyen = null;
                }
                else if (RoleType == "Student")
                {
                    tk.MaTKBCN = null;
                    tk.PhanQuyen = "Student";
                }
                else // Admin
                {
                    tk.MaTKBCN = null;
                    tk.PhanQuyen = null;
                }
                db.SaveChanges();
                TempData["SuccessMsg"] = "Đã phân quyền dựa trên mã thành công!";
            }
            return RedirectToAction("AccountManagement");
        }

        // 3. KHÓA / MỞ KHÓA TÀI KHOẢN (Update trạng thái)
        [HttpPost]
        public ActionResult ToggleStatus(string id) // id là MaTK (Ví dụ: TK_AUTO_1)
        {
            var tk = db.TaiKhoan.Find(id);
            if (tk != null)
            {
                // A. Đổi trạng thái tài khoản
                tk.TrangThai = (tk.TrangThai == "Active") ? "Locked" : "Active";

                // B. ĐỒNG BỘ: Tìm thành viên dựa trên TenDangNhap (chính là MSSV)
                // Dùng FirstOrDefault để tìm cho chính xác theo cột MaThanhVien
                var tv = db.ThanhVien.FirstOrDefault(m => m.MaThanhVien == tk.TenDangNhap);

                if (tv != null)
                {
                    // Nếu tài khoản Active thì thành viên Active, nếu tài khoản Locked thì thành viên 'Khóa'
                    tv.TrangThai = (tk.TrangThai == "Active") ? "Active" : "Khóa";
                }

                db.SaveChanges(); // Lưu cả 2 thay đổi xuống DB cùng lúc
                TempData["SuccessMsg"] = "Đã đồng bộ trạng thái khóa/mở cho toàn hệ thống!";
            }
            return RedirectToAction("AccountManagement");
        }

        // 4. XÓA TÀI KHOẢN
        [HttpPost]
        public ActionResult DeleteAccount(string id)
        {
            var tk = db.TaiKhoan.Find(id);
            if (tk != null)
            {
                string tenTK = tk.TenDangNhap;
                db.TaiKhoan.Remove(tk);

                // GỌI HÀM GHI NHẬT KÝ Ở ĐÂY
                AuditLog("Admin đã xóa tài khoản: " + tenTK);

                db.SaveChanges();
            }
            return RedirectToAction("AccountManagement");
        }

        // 1. TRANG QUẢN TRỊ HỆ THỐNG & NHẬT KÝ
        public ActionResult SystemAdministration(string searchString, DateTime? fromDate, DateTime? toDate)
        {
            var logs = db.NhatKyHeThong.AsQueryable();

            // Lọc theo từ khóa (Hoạt động)
            if (!string.IsNullOrEmpty(searchString))
            {
                logs = logs.Where(l => l.HoatDong.Contains(searchString));
            }

            // Lọc theo khoảng thời gian
            if (fromDate.HasValue)
            {
                logs = logs.Where(l => l.Thoigiang >= fromDate.Value);
            }
            if (toDate.HasValue)
            {

                var end = toDate.Value.AddDays(1);
                logs = logs.Where(l => l.Thoigiang < end);
            }

            return View(logs.OrderByDescending(l => l.Thoigiang).ToList());
        }

        // 2. SAO LƯU DỮ LIỆU (BACKUP)
        [HttpPost]
        public ActionResult BackupDatabase()
        {
            try
            {
                string dbName = db.Database.Connection.Database;
                string fileName = dbName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".bak";

                string path = Server.MapPath("~/App_Data/" + fileName);

                string sqlCommand = $"BACKUP DATABASE [{dbName}] TO DISK = '{path}'";
                db.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, sqlCommand);

                TempData["SuccessMsg"] = "Đã sao lưu dữ liệu thành công! File: " + fileName;
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = "Lỗi sao lưu: " + ex.Message;
            }
            return RedirectToAction("SystemAdministration");
        }

        [HttpPost]
        public ActionResult RestoreDatabase()
        {
            TempData["ErrorMsg"] = "Chức năng Phục hồi yêu cầu ngắt kết nối hệ thống. Vui lòng liên hệ kỹ thuật!";
            return RedirectToAction("SystemAdministration");
        }
    }
}