using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Webbanhan.Models;

namespace Webbanhan.Controllers
{
    public class AccountController : Controller
    {
        // Giữ nguyên tên Context của bạn
        ShopBanHangEntities db = new ShopBanHangEntities();

        // 1. ĐĂNG KÝ
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User _user)
        {
            if (ModelState.IsValid)
            {
                var check = db.Users.FirstOrDefault(s => s.Username == _user.Username);
                if (check == null)
                {
                    _user.Role = "Customer";
                    db.Users.Add(_user);
                    db.SaveChanges();
                    return RedirectToAction("Login");
                }
                else
                {
                    ViewBag.Error = "Tài khoản đã tồn tại";
                    return View();
                }
            }
            return View();
        }

        // 2. ĐĂNG NHẬP
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Đổi tên tham số thành loginInput để khớp với form mới
        public ActionResult Login(string loginInput, string password)
        {
            if (ModelState.IsValid)
            {
                // LOGIC ĐĂNG NHẬP THÔNG MINH (QUAN TRỌNG)
                // Tìm user có Username HOẶC Email HOẶC FullName trùng với loginInput
                // Lưu ý: Cần kiểm tra null cho các trường có thể null
                var user = db.Users.FirstOrDefault(s =>
                    (s.Username == loginInput ||
                     (s.Email != null && s.Email == loginInput) ||
                     (s.FullName != null && s.FullName == loginInput))
                    && s.Password == password);

                // Nếu DB có cột Phone thì thêm vào điều kiện OR: || (s.Phone != null && s.Phone == loginInput)

                if (user != null)
                {
                    Session["User"] = user;
                    Session["FullName"] = user.FullName; // Lưu tên để hiện trên menu

                    // --- PHÂN QUYỀN CHUYỂN HƯỚNG ---
                    if (user.Role == "Admin")
                    {
                        // Nếu là Admin -> Vào trang quản lý
                        return RedirectToAction("Index", "Products");
                    }
                    else
                    {
                        // Nếu là Khách -> Về trang chủ
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng";
                    return View();
                }
            }
            return View();
        }

        // 3. ĐĂNG XUẤT
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        // 4. HÀM HỖ TRỢ MENU
        [ChildActionOnly]
        public ActionResult GetUserStatus()
        {
            if (Session["User"] != null)
            {
                return PartialView("_UserLoggedIn", (User)Session["User"]);
            }
            return PartialView("_UserLoggedOut");
        }

        // 5. HỒ SƠ CÁ NHÂN
        public ActionResult Profile()
        {
            if (Session["User"] == null) return RedirectToAction("Login");

            var userSession = Session["User"] as Webbanhan.Models.User;
            var user = db.Users.Find(userSession.Id);

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProfile(Webbanhan.Models.User model)
        {
            if (Session["User"] == null) return RedirectToAction("Login");

            var userInDb = db.Users.Find(model.Id);

            if (userInDb != null)
            {
                userInDb.FullName = model.FullName;
                userInDb.Email = model.Email;

                // Kiểm tra xem DB có cột Phone/Address chưa để tránh lỗi
                // (Dùng Reflection để an toàn nếu bạn chưa update DB)
                var phoneProp = userInDb.GetType().GetProperty("Phone");
                if (phoneProp != null) phoneProp.SetValue(userInDb, model.GetType().GetProperty("Phone")?.GetValue(model));

                var addrProp = userInDb.GetType().GetProperty("Address");
                if (addrProp != null) addrProp.SetValue(userInDb, model.GetType().GetProperty("Address")?.GetValue(model));

                db.Entry(userInDb).State = EntityState.Modified;
                db.SaveChanges();

                Session["User"] = userInDb;
                TempData["SuccessMsg"] = "Cập nhật hồ sơ thành công!";
            }

            return RedirectToAction("Profile");
        }

        // 6. LỊCH SỬ ĐƠN HÀNG (Giữ lại cho bạn)
        public ActionResult OrderHistory()
        {
            if (Session["User"] == null) return RedirectToAction("Login");

            var user = (User)Session["User"];
            var orders = db.Orders.Where(o => o.UserId == user.Id).OrderByDescending(o => o.OrderDate).ToList();

            return View(orders);
        }
    }
}