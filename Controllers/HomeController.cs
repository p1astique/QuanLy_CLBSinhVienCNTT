using QuanLy_CLBSinhVienCNTT.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace QuanLy_CLBSinhVienCNTT.Controllers
{
    public class HomeController : Controller
    {
        QuanLyCLB_DBEntities db = new QuanLyCLB_DBEntities();
        public ActionResult Index()
        {
            var dssukien = db.SuKien.ToList();
            return View(dssukien);
        }

        // GET: Home/ClubDetail
        [HttpGet]
        public ActionResult Detail()
        {
            return View();
        }
        // 1. Hàm GET để mở trang cá nhân
        // Đừng quên thêm: using System.Data.Entity; ở trên cùng file sếp nhé
        [HttpGet]
        public ActionResult StudentProfile()
        {
            if (Session["MaTK"] == null) return RedirectToAction("Login", "Account");

            string maSV = Session["MaTK"].ToString();

            // Tự động lấy lịch sử tham gia của người đang đăng nhập
            var history = db.ThamGiaSuKien
                            .Include(t => t.SuKien)
                            .Where(t => t.MaThanhVien == maSV)
                            .ToList();

            ViewBag.StudentId = maSV;
            ViewBag.StudentName = Session["TenNguoiDung"];
            ViewBag.ClassName = "Công nghệ Thông tin";
            ViewBag.Clubs = "CLB Tin học";
            ViewBag.Points = 100;

            return View(history);
        }

        [HttpPost]
        public ActionResult StudentProfile(string SearchStudentId)
        {
            if (string.IsNullOrEmpty(SearchStudentId)) return View();

            var history = db.ThamGiaSuKien
                            .Include(t => t.SuKien)
                            .Where(t => t.MaThanhVien == SearchStudentId)
                            .ToList();

            ViewBag.StudentId = SearchStudentId;
            ViewBag.StudentName = Session["TenNguoiDung"];
            ViewBag.ClassName = "Công nghệ Thông tin";
            ViewBag.Clubs = "CLB Tin học";
            ViewBag.Points = 100;

            return View(history);
        }

        // 2. Hàm xử lý khi sinh viên bấm nút GỬI ĐƠN
        [HttpPost]
        public ActionResult Detail(string MaThanhVien, string VaiTro, DateTime NgayGiaNhap, bool TrangThai)
        {
            try
            {
                // Kiểm tra an toàn ở backend (đề phòng ai đó bypass HTML5)
                if (string.IsNullOrEmpty(MaThanhVien) || string.IsNullOrEmpty(VaiTro))
                {
                    TempData["ErrorMessage"] = "Lỗi: Vui lòng điền đầy đủ các trường bắt buộc có dấu (*).";
                    return View(); // Trả về lại trang form nếu lỗi
                }

                // Tạo một đơn đăng ký mới
                var newRegistration = new ThanhVien
                {
                    MaThanhVien = MaThanhVien,
                    VaiTro = VaiTro,
                    NgayGiaNhap = NgayGiaNhap,
                    TrangThai = TrangThai ? "Active" : "Pending", // Nếu checkbox được tick thì Active, ngược lại Pending
                };

                // Lưu vào cơ sở dữ liệu
                db.ThanhVien.Add(newRegistration);
                db.SaveChanges();

                // Báo thành công
                TempData["SuccessMessage"] = "Gửi đơn thành công! Ban Chủ Nhiệm sẽ xem xét và liên hệ với bạn sớm nhất.";

                // Gửi xong thì load lại trang cho mới
                return RedirectToAction("Detail");
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = "Hệ thống đang bận, không thể gửi đơn lúc này: " + ex.Message;
                return View();
            }
        }

        // GET: Home/RegisterClub
        [HttpGet]
        public ActionResult RegisterClub()
        {
            return View();
        }

        [HttpPost]
        public ActionResult RegisterClub(string mssv, string hoTen, string email, string sdt, string lyDo)
        {
            try
            {
                // 1. Kiểm tra xem MSSV này đã nộp đơn nào đang chờ duyệt không
                var check = db.ThamGiaCLB.FirstOrDefault(t => t.MSSV == mssv && t.TrangThai == "Chờ duyệt");
                if (check != null)
                {
                    TempData["ErrorMsg"] = "Bạn đã có một đơn đăng ký đang chờ xử lý rồi!";
                    return RedirectToAction("Detail");
                }

                // 2. Tạo đối tượng đơn mới
                var don = new QuanLy_CLBSinhVienCNTT.Models.Data.ThamGiaCLB();
                don.MaDon = "DON" + DateTime.Now.ToString("yyMMddHHmmss");
                don.MSSV = mssv;
                don.HoTen = hoTen;
                don.Email = email;
                don.SDT = sdt;
                don.LyDo = lyDo;
                don.NgayGui = DateTime.Now;
                don.TrangThai = "Chờ duyệt";

                db.ThamGiaCLB.Add(don);
                db.SaveChanges();

                // 3. Thông báo thành công
                TempData["SuccessMsg"] = "Gửi đơn thành công! Chờ tin vui từ Ban Chủ Nhiệm nha.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = "Lỗi hệ thống: " + ex.Message;
            }

            return RedirectToAction("Detail");
        }

        // 1. Trang danh sách sự kiện
        public ActionResult Activities()
        {
            // Lấy toàn bộ danh sách từ bảng SuKien trong DB
            var events = db.SuKien.ToList();
            return View(events);
        }

        // 2. Hàm xử lý đăng ký (Dùng Ajax cho mượt)
        [HttpPost]
        public ActionResult RegisterEvent(string maSK)
        {
            if (Session["MaTK"] == null) return Json(new { success = false, message = "Vui lòng đăng nhập!" });

            string maTV = Session["MaTK"].ToString();

            try
            {
                // 1. TỰ ĐỘNG CẬP NHẬT TƯ CÁCH THÀNH VIÊN (Nếu chưa có)
                var tonTai = db.ThanhVien.Any(t => t.MaThanhVien == maTV);
                if (!tonTai)
                {
                    // Nếu chưa có trong bảng ThanhVien, mình tự thêm vào luôn cho khỏi lỗi Khóa ngoại
                    var tvMoi = new ThanhVien
                    {
                        MaThanhVien = maTV,
                        VaiTro = "Thành viên",
                        NgayGiaNhap = DateTime.Now,
                        TrangThai = "Active"
                    };
                    db.ThanhVien.Add(tvMoi);
                    db.SaveChanges(); // Lưu vào bảng ThanhVien trước
                }

                // 2. KIỂM TRA ĐĂNG KÝ TRÙNG
                var isExist = db.ThamGiaSuKien.Any(t => t.MaSuKien == maSK && t.MaThanhVien == maTV);
                if (isExist) return Json(new { success = false, message = "Bạn đã đăng ký rồi!" });

                // 3. ĐĂNG KÝ SỰ KIỆN
                var join = new ThamGiaSuKien
                {
                    MaSuKien = maSK,
                    MaThanhVien = maTV,
                    NgayToChuc = DateTime.Now,
                    ChuDe = "Web Registration",
                    SoLuong = 1
                };

                db.ThamGiaSuKien.Add(join);
                db.SaveChanges();

                return Json(new { success = true, message = "Đăng ký thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        [HttpGet]
        public ActionResult AllNotifications()
        {
            var notis = new System.Collections.Generic.List<QuanLy_CLBSinhVienCNTT.Models.NotificationItem>()
            {
                new QuanLy_CLBSinhVienCNTT.Models.NotificationItem
                {
                    Id = "NOTI_01",
                    Title = "Sự kiện đang diễn ra: Sinh Hoạt Chuyên đề MVC",
                    Date = DateTime.Now.AddDays(3),
                    Type =  "CheckIn",
                    IsRead = false,
                },
                new QuanLy_CLBSinhVienCNTT.Models.NotificationItem
                {
                    Id = "NOTI_01",
                    Title = "Yêu cầu 'Tổ chức Hackathon' của bạn đã được Khoa THÔNG QUA.",
                    Date = DateTime.Now.AddDays(-1),
                    Type =  "Info",
                    IsRead = true,
                },
                new QuanLy_CLBSinhVienCNTT.Models.NotificationItem
                {
                    Id = "NOTI_01",
                    Title = "Yêu cầu 'Tổ chức Hackathon' của bạn đã được Khoa THÔNG QUA.",
                    Date = DateTime.Now.AddDays(-1),
                    Type =  "Info",
                    IsRead = true,
                },

            };
            return View(notis);
        }

        [HttpGet]
        public ActionResult NotificationDetail(string id)
        {
            ViewBag.NotiId = id;

            // Giả lập logic lấy nội dung chi tiết dựa trên ID
            if (id == "NOTI_01")
            {
                ViewBag.Title = "Thông báo điểm danh: Sinh hoạt chuyên đề MVC";
                ViewBag.Content = "Buổi sinh hoạt chuyên đề 'ASP.NET MVC Thực chiến' đang diễn ra tại Phòng Lab 04. Vui lòng bấm nút bên dưới để điểm danh có mặt.";
                ViewBag.Type = "CheckIn"; // Để hiện nút Điểm danh
                ViewBag.EventId = "SH_MVC_001";
                ViewBag.StudentId = "200123001"; // MSSV mặc định
            }
            else
            {
                ViewBag.Title = "Phản hồi yêu cầu: Tổ chức Hackathon 2026";
                ViewBag.Content = "Văn bản số 123/CNTT: Khoa CNTT đồng ý chủ trương tổ chức sự kiện Hackathon. BCN CLB cần bổ sung kế hoạch tài chính chi tiết trước ngày 30/04.";
                ViewBag.Type = "Info";
            }

            return View();
        }
        [HttpPost]
        public ActionResult HuyDangKy(string maSK)
        {
            // 1. Kiểm tra đăng nhập
            if (Session["MaTK"] == null)
                return Json(new { success = false, message = "Vui lòng đăng nhập!" });

            string maSV = Session["MaTK"].ToString();

            try
            {
                // 2. Tìm dòng dữ liệu đăng ký trong bảng ThamGiaSuKien
                var dangKy = db.ThamGiaSuKien.FirstOrDefault(t => t.MaSuKien == maSK && t.MaThanhVien == maSV);

                if (dangKy == null)
                    return Json(new { success = false, message = "Không tìm thấy thông tin đăng ký!" });

                // 3. RÀNG BUỘC THỜI GIAN:
                // Nếu thời gian sự kiện nhỏ hơn hoặc bằng thời gian hiện tại => Không cho hủy
                if (dangKy.SuKien.ThoiGian <= DateTime.Now)
                {
                    return Json(new { success = false, message = "Sự kiện đã hoặc đang diễn ra, sếp không thể hủy đăng ký lúc này!" });
                }

                // 4. Xóa dữ liệu và lưu lại
                db.ThamGiaSuKien.Remove(dangKy);
                db.SaveChanges();

                return Json(new { success = true, message = "Đã hủy đăng ký thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}