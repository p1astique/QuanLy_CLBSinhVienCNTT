using QuanLy_CLBSinhVienCNTT.Models;
using QuanLy_CLBSinhVienCNTT.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace QuanLy_CLBSinhVienCNTT.Controllers
{
    public class ManagerController : Controller
    {
        QuanLyCLB_DBEntities db = new QuanLyCLB_DBEntities();
        // 1. DASHBOARD BCN
        public ActionResult Index()
        {
            if (Session["Role"]?.ToString() != "Manager") return RedirectToAction("Login", "Account");

            ViewBag.TotalMembers = db.ThanhVien.Count();
            ViewBag.TotalEvents = db.SuKien.Count();
            ViewBag.PendingCount = db.ThamGiaCLB.Count(t => t.TrangThai == "Chờ duyệt");

            ViewBag.RecentMembers = db.ThanhVien.OrderByDescending(m => m.NgayGiaNhap).Take(5).ToList();
            ViewBag.RecentEvents = db.SuKien.OrderByDescending(s => s.ThoiGian).Take(3).ToList();

            ViewBag.RecentDocs = db.VanBanGiaoTiep.OrderByDescending(v => v.NgayGui).Take(3).ToList();

            return View();
        }
        // 2. QUẢN LÝ THÀNH VIÊN & XÉT DUYỆT ĐƠN
        public ActionResult MemberManagement()
        {
            var danhSachChoDuyet = db.ThamGiaCLB
                                     .Where(t => t.TrangThai == "Chờ duyệt")
                                     .ToList();

            ViewBag.ThanhVienChinhThuc = db.ThanhVien.OrderBy(m => m.MaThanhVien).ToList();

            return View(danhSachChoDuyet);
        }

        [HttpPost]
        public ActionResult DuyetThanhVien(string mssv)
        {
            if (Session["Role"]?.ToString() != "Manager") return RedirectToAction("Login", "Account");

            try
            {
                // 1. Tìm đơn xin gia nhập trong bảng ThamGiaCLB
                var don = db.ThamGiaCLB.FirstOrDefault(d => d.MSSV == mssv && d.TrangThai == "Chờ duyệt");

                if (don != null)
                {
                    // 2. Đổi trạng thái đơn
                    don.TrangThai = "Đã duyệt";

                    // 3. THÊM VÀO BẢNG ThanhVien
                    var tv = new QuanLy_CLBSinhVienCNTT.Models.Data.ThanhVien();
                    tv.MaThanhVien = don.MSSV;
                    tv.VaiTro = "Thành viên";
                    tv.NgayGiaNhap = DateTime.Now;
                    tv.TrangThai = "Active";
                    db.ThanhVien.Add(tv);

                    // 4. AUTO TẠO TÀI KHOẢN (Cho sinh viên đăng nhập)
                    var checkAccount = db.TaiKhoan.FirstOrDefault(t => t.TenDangNhap == mssv);
                    if (checkAccount == null)
                    {
                        var tk = new QuanLy_CLBSinhVienCNTT.Models.Data.TaiKhoan();
                        tk.MaTK = "TK" + DateTime.Now.ToString("yyMMddHHmmss");
                        tk.TenDangNhap = don.MSSV;
                        tk.MatKhau = "123";
                        tk.TrangThai = "Active";
                        tk.MaTKBCN = null;
                        tk.PhanQuyen = "Student";

                        db.TaiKhoan.Add(tk);
                    }

                    db.SaveChanges();
                    TempData["SuccessMsg"] = $"Đã DUYỆT đơn, thêm vào CLB và cấp nick (Pass: 123) cho MSSV {mssv}!";
                }
                else
                {
                    TempData["ErrorMsg"] = "Đơn này không tồn tại hoặc đã bị xử lý mất rồi!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = "Lỗi hệ thống: " + ex.Message;
            }

            return RedirectToAction("MemberManagement");
        }

        [HttpPost]
        public ActionResult RejectApplication(string mssv)
        {
            // BCN từ chối thì đổi trạng thái trong bảng ThamGiaCLB
            var don = db.ThamGiaCLB.FirstOrDefault(d => d.MSSV == mssv && d.TrangThai == "Chờ duyệt");
            if (don != null)
            {
                don.TrangThai = "Từ chối";
                db.SaveChanges();
                TempData["SuccessMsg"] = $"Đã TỪ CHỐI đơn gia nhập của MSSV {mssv}.";
            }
            return RedirectToAction("MemberManagement");
        }

        [HttpPost]
        public ActionResult EditMember(string maSV, string vaiTro)
        {
            if (Session["Role"]?.ToString() != "Manager") return RedirectToAction("Login", "Account");

            try
            {
                var tv = db.ThanhVien.Find(maSV);
                if (tv != null)
                {
                    tv.VaiTro = vaiTro;
                    db.SaveChanges();
                    TempData["SuccessMsg"] = "Đã cập nhật vai trò thành công!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("MemberManagement");
        }

        [HttpPost]
        public ActionResult DeleteMember(string id)
        {
            var tv = db.ThanhVien.Find(id);
            if (tv != null)
            {
                db.ThanhVien.Remove(tv);
                db.SaveChanges();
                TempData["SuccessMsg"] = $"Đã XÓA VĨNH VIỄN mã {id} khỏi CLB.";
            }
            return RedirectToAction("MemberManagement");
        }

        public ActionResult ActivityManagement()
        {
            var danhSach = db.SuKien.ToList();
            return View(danhSach);
        }

        [HttpGet]
        public ActionResult CreateActivity() { return View(); }

        [HttpPost]
        public ActionResult CreateActivity(string MaSuKien, string TenSuKien, string ThoiGian, string DiaDiem, string MoTa)
        {
            if (Session["Role"]?.ToString() != "Manager") return RedirectToAction("Login", "Account");

            try
            {
                DateTime ngayKiemTra;
                DateTime.TryParse(ThoiGian, out ngayKiemTra);

                var sk = new QuanLy_CLBSinhVienCNTT.Models.Data.SuKien();
                sk.MaSuKien = MaSuKien;
                sk.TenSuKien = TenSuKien;
                sk.MoTa = MoTa;
                sk.ThoiGian = ngayKiemTra;
                sk.DiaDiem = DiaDiem;

                // 👉 CHỐT TRẠNG THÁI CHỜ DUYỆT:
                sk.TrangThai = "Pending";

                db.SuKien.Add(sk);
                db.SaveChanges();

                TempData["SuccessMsg"] = "Đã gửi kế hoạch hoạt động [" + TenSuKien + "] lên Khoa chờ duyệt!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = "Lỗi khi tạo kế hoạch: " + ex.Message;
            }

            return RedirectToAction("ActivityManagement");
        }

        public ActionResult DeleteActivity(string id)
        {
            var sk = db.SuKien.Find(id);
            if (sk != null)
            {
                db.SuKien.Remove(sk);
                db.SaveChanges();
                TempData["SuccessMsg"] = "Đã xóa sự kiện!";
            }
            return RedirectToAction("ActivityManagement");
        }
        // 4. MODULE ĐIỂM DANH (ATTENDANCE)
        public ActionResult RecordAttendance(string eventId)
        {
            // 1. Luôn lấy danh sách tất cả sự kiện để đổ vào cái ô "Chọn sự kiện"
            ViewBag.AllEvents = db.SuKien.ToList();

            // 2. Nếu sếp mới bấm từ Sidebar (eventId sẽ bị null)
            if (string.IsNullOrEmpty(eventId))
            {
                ViewBag.Msg = "Vui lòng chọn một sự kiện để bắt đầu điểm danh.";
                return View(new List<ThanhVien>()); // Trả về trang trống, chờ sếp chọn sự kiện
            }

            // 3. Nếu sếp đã chọn sự kiện, lọc ra danh sách những người đã đăng ký
            var dsDangKy = db.ThamGiaSuKien
                             .Where(t => t.MaSuKien == eventId)
                             .Select(t => t.ThanhVien)
                             .ToList();

            ViewBag.SelectedEvent = eventId;
            return View(dsDangKy);
        }

        [HttpPost]
        public ActionResult SaveAttendance(string eventId, List<string> selectedMembers)
        {
            try
            {
                // Xóa dữ liệu điểm danh cũ của sự kiện này để ghi đè cái mới (Tránh trùng)
                var oldData = db.ThamGiaSuKien.Where(t => t.MaSuKien == eventId);
                db.ThamGiaSuKien.RemoveRange(oldData);

                if (selectedMembers != null)
                {
                    foreach (var mId in selectedMembers)
                    {
                        var record = new ThamGiaSuKien
                        {
                            MaSuKien = eventId,
                            MaThanhVien = mId,
                            NgayToChuc = DateTime.Now,
                            ChuDe = "Điểm danh định kỳ",
                            SoLuong = 1
                        };
                        db.ThamGiaSuKien.Add(record);
                    }
                }
                db.SaveChanges();
                TempData["SuccessMsg"] = "Đã cập nhật danh sách điểm danh thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = "Lỗi khi lưu điểm danh: " + ex.Message;
            }
            return RedirectToAction("RecordAttendance", new { eventId = eventId });
        }

        // 5. MODULE BÁO CÁO (REPORTS)
        public ActionResult Reports()
        {
            if (Session["Role"]?.ToString() != "Manager") return RedirectToAction("Login", "Account");

            var thuChiThang = db.PhieuThuChi.ToList();

            var dataThu = new List<double>();
            var dataChi = new List<double>();
            var labelsThang = new List<string>();

            for (int i = 5; i >= 0; i--)
            {
                var thang = DateTime.Now.AddMonths(-i);
                labelsThang.Add("Tháng " + thang.Month);

                var tongThu = thuChiThang.Where(p => p.LoaiPhieu == "Thu" && p.NgayTao.Value.Month == thang.Month)
                                         .Sum(p => (double?)p.SoTien) ?? 0;
                dataThu.Add(tongThu);

                var tongChi = thuChiThang.Where(p => p.LoaiPhieu == "Chi" && p.NgayTao.Value.Month == thang.Month)
                                         .Sum(p => (double?)p.SoTien) ?? 0;
                dataChi.Add(tongChi);
            }

            var vbs = db.VanBanGiaoTiep.ToList();
            ViewBag.CountDuyet = vbs.Count(v => (v.TrangThai ?? "").Trim() == "Đã duyệt");
            ViewBag.CountCho = vbs.Count(v => (v.TrangThai ?? "").Trim() == "Chờ duyệt" || string.IsNullOrEmpty(v.TrangThai));
            ViewBag.CountTuChoi = vbs.Count(v => (v.TrangThai ?? "").Trim() == "Từ chối");

            ViewBag.LabelsThang = Newtonsoft.Json.JsonConvert.SerializeObject(labelsThang);
            ViewBag.DataThu = Newtonsoft.Json.JsonConvert.SerializeObject(dataThu);
            ViewBag.DataChi = Newtonsoft.Json.JsonConvert.SerializeObject(dataChi);

            ViewBag.TotalIncome = thuChiThang.Where(p => p.LoaiPhieu == "Thu").Sum(p => (double?)p.SoTien) ?? 0;
            ViewBag.TotalExpense = thuChiThang.Where(p => p.LoaiPhieu == "Chi").Sum(p => (double?)p.SoTien) ?? 0;
            ViewBag.CountMembers = db.ThanhVien.Count();
            ViewBag.Balance = (double)ViewBag.TotalIncome - (double)ViewBag.TotalExpense;

            return View();
        }

        // 6. MODULE VĂN BẢN GIAO TIẾP (DOCUMENTS)
        public ActionResult DocumentManagement()
        {
            var docs = db.VanBanGiaoTiep.OrderByDescending(v => v.NgayGui).ToList();
            return View(docs);
        }

        [HttpPost]
        public ActionResult SendDocument(string LoaiVanBan, string NoiDung, string NguoiNhan)
        {
            try
            {
                var vb = new QuanLy_CLBSinhVienCNTT.Models.Data.VanBanGiaoTiep();
                // Tự động sinh mã văn bản
                vb.MaVanBan = "VB" + DateTime.Now.ToString("yyMMddHHmmss");
                vb.LoaiVanBan = LoaiVanBan;
                vb.NoiDung = NoiDung;
                vb.NguoiNhan = NguoiNhan; // Mặc định là gửi cho 'Khoa CNTT'
                vb.NgayGui = DateTime.Now;

                db.VanBanGiaoTiep.Add(vb);
                db.SaveChanges();
                TempData["SuccessMsg"] = "Đã gửi " + LoaiVanBan + " lên Khoa thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = "Lỗi khi gửi văn bản: " + ex.Message;
            }
            return RedirectToAction("DocumentManagement");
        }

        // 7. MODULE QUẢN LÝ THU CHI (FINANCE)
        public ActionResult FinanceManagement()
        {
            // Lấy danh sách phiếu thu chi, sắp xếp mới nhất lên đầu
            var list = db.PhieuThuChi.OrderByDescending(p => p.NgayTao).ToList();
            return View(list);
        }

        [HttpPost]
        public ActionResult CreateVoucher(string LoaiPhieu, double SoTien, string LyDo)
        {
            try
            {
                var ptc = new QuanLy_CLBSinhVienCNTT.Models.Data.PhieuThuChi();
                // Tự động sinh mã phiếu (VD: PT240418... hoặc PC240418...)
                ptc.MaPhieu = (LoaiPhieu == "Thu" ? "PT" : "PC") + DateTime.Now.ToString("yyMMddHHmmss");
                ptc.LoaiPhieu = LoaiPhieu;
                ptc.SoTien = SoTien;
                ptc.LyDo = LyDo;
                ptc.NgayTao = DateTime.Now;

                ptc.MaTKBCN = Session["MaBCN"]?.ToString();

                db.PhieuThuChi.Add(ptc);
                db.SaveChanges();
                TempData["SuccessMsg"] = "Đã lập phiếu " + LoaiPhieu + " thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = "Lỗi khi lập phiếu: " + ex.Message;
            }
            return RedirectToAction("FinanceManagement");
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult CreateDocument(VanBanGiaoTiep vb)
        {
            // Lấy mã người dùng đang đăng nhập từ Session
            string maNguoiGui = Session["MaTKBCN"]?.ToString();

            // Nếu không thấy mã (chưa đăng nhập), bắt quay lại trang Login
            if (string.IsNullOrEmpty(maNguoiGui)) return RedirectToAction("Login", "Account");

            // TRƯỚC KHI LƯU: Gán mã này vào đơn
            vb.MaTKBCN = maNguoiGui;

            // Các code khác như NgayGui, TrangThai... giữ nguyên
            db.VanBanGiaoTiep.Add(vb);
            db.SaveChanges();

            return RedirectToAction("DocumentManagement");
        }
        public ActionResult RequestStatus()
        {
            if (Session["Role"]?.ToString() != "Manager") return RedirectToAction("Login", "Account");

            // Lấy toàn bộ văn bản của BCN đã gửi, xếp cái mới nhất lên đầu
            var list = db.VanBanGiaoTiep.OrderByDescending(v => v.NgayGui).ToList();
            return View(list);
        }
        // 1. Hàm để mở trang Cá nhân
        [HttpGet]
        public ActionResult StudentProfile()
        {
            // Kiểm tra đăng nhập
            if (Session["MaTK"] == null) return RedirectToAction("Login", "Account");

            string maSV = Session["MaTK"].ToString();

            // Lấy danh sách các sự kiện mà sinh viên này ĐÃ ĐĂNG KÝ
            var dsDaDangKy = db.ThamGiaSuKien.Where(t => t.MaThanhVien == maSV).ToList();

            return View(dsDaDangKy);
        }

        // 2. Hàm xử lý Hủy đăng ký (Dùng Ajax)
        [HttpPost]
        public ActionResult StudentProfile(string SearchStudentId)
        {
            if (string.IsNullOrEmpty(SearchStudentId)) return View();

            var history = db.ThamGiaSuKien
                            .Include(t => t.SuKien)
                            .Where(t => t.MaThanhVien == SearchStudentId)
                            .ToList();

            // Gán lại thông tin để hiển thị bên trái cái Avatar
            ViewBag.StudentId = SearchStudentId;
            ViewBag.StudentName = Session["TenNguoiDung"];
            ViewBag.ClassName = "Công nghệ Thông tin";
            ViewBag.Clubs = "CLB Tin học";
            ViewBag.Points = 100;

            return View(history);
        }

    }
}