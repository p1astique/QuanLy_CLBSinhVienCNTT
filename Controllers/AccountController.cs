using QuanLy_CLBSinhVienCNTT.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;

namespace QuanLy_CLBSinhVienCNTT.Controllers
{
    public class AccountController : Controller
    {
        QuanLyCLB_DBEntities db = new QuanLyCLB_DBEntities();

        // 1. HÀM HIỂN THỊ TRANG ĐĂNG NHẬP (Chỉ kiểm tra xem đã login chưa)
        [HttpGet]
        public ActionResult Login()
        {

            if (Session["Role"] != null)
            {
                if (Session["Role"].ToString() == "Admin") return RedirectToAction("AccountManagement", "Admin");
                if (Session["Role"].ToString() == "Manager") return RedirectToAction("Index", "Manager");
            }
            return View();
        }


        // 2. HÀM XỬ LÝ KHI BẤM NÚT ĐĂNG NHẬP
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var account = db.TaiKhoan.FirstOrDefault(t => t.TenDangNhap == username && t.MatKhau == password);

            if (account != null)
            {
                Session["MaTKBCN"] = account.MaTK;
                if (account.TrangThai != "Active")
                {
                    ViewBag.Error = "Tài khoản của bạn đã bị khóa!";
                    return View();
                }

                Session["UserAccount"] = account;
                Session["MaTK"] = account.MaTK;

                //PHÂN QUYỀN 3 CẤP
                // 1. KIỂM TRA QUYỀN BAN CHỦ NHIỆM TRƯỚC
                if (!string.IsNullOrEmpty(account.MaTKBCN))
                {
                    Session["Role"] = "Manager";
                    Session["MaBCN"] = account.MaTKBCN;

                    var bcn = db.ThanhVienBanChuNhiem.FirstOrDefault(b => b.MaTKBCN == account.MaTKBCN);
                    Session["TenNguoiDung"] = bcn != null ? bcn.TenThanhVienBCN : account.TenDangNhap;

                    return RedirectToAction("Index", "Manager");
                }
                // 2. NẾU KHÔNG PHẢI BCN -> KIỂM TRA CÓ PHẢI SINH VIÊN KHÔNG
                else if (account.PhanQuyen == "Student")
                {
                    Session["Role"] = "Student";
                    // Tạm thời lấy username làm tên hiển thị, sau này nối với bảng ThanhVien lấy tên thật sau
                    Session["TenNguoiDung"] = account.TenDangNhap;

                    // Đá sinh viên về trang chủ của Sinh viên (Ông có thể tạo HomeController sau)
                    return RedirectToAction("Index", "Home");
                }
                // 3. CÒN LẠI (MaTKBCN rỗng + PhanQuyen rỗng) -> CHẮC CHẮN LÀ ADMIN
                else
                {
                    Session["Role"] = "Admin";
                    Session["TenNguoiDung"] = "Quản trị viên";
                    return RedirectToAction("Dashboard", "Admin");
                }
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View();
        }
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();

            return RedirectToAction("Login", "Account");
        }
    }
}