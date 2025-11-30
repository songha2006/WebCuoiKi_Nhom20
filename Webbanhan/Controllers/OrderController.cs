using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Webbanhan.Models;

namespace Webbanhan.Controllers
{
    // Đổi tên class thành OrderController (số ít) cho khớp với tên file mày lỡ tạo
    public class OrderController : Controller
    {
        // --- KHAI BÁO KẾT NỐI CSDL ---
        // LƯU Ý: Nếu máy mày báo lỗi đỏ dòng dưới thì sửa WebbanhanEntities thành tên đúng (như QuanLyBanHangEntities...)
        ShopBanHangEntities db = new ShopBanHangEntities();

        // GET: Order
        public ActionResult Index()
        {
            var user = Session["User"] as Webbanhan.Models.User;

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy danh sách đơn hàng
            var listOrders = db.Orders.Where(n => n.UserId == user.Id)
                                      .OrderByDescending(n => n.OrderDate)
                                      .ToList();

            return View(listOrders);
        }
        // --- Xem chi tiết đơn hàng ---
        public ActionResult Details(int id)
        {
            var user = Session["User"] as Webbanhan.Models.User;
            if (user == null) return RedirectToAction("Login", "Account");

            // Tìm đơn hàng theo ID và phải đúng là của User đang đăng nhập (Bảo mật)
            var order = db.Orders.FirstOrDefault(n => n.Id == id && n.UserId == user.Id);

            if (order == null)
            {
                // Nếu không tìm thấy hoặc cố tình xem đơn người khác thì đá về danh sách
                return RedirectToAction("Index");
            }

            // Trả về View chi tiết
            return View(order);
        }
        // 3. Hủy đơn hàng (Hàm mày đang bị lỗi là hàm này)
        public ActionResult CancelOrder(int id)
        {
            var user = Session["User"] as Webbanhan.Models.User;
            if (user == null) return RedirectToAction("Login", "Account");

            // Tìm đơn hàng
            var order = db.Orders.FirstOrDefault(n => n.Id == id && n.UserId == user.Id);

            if (order != null)
            {
                // Chỉ cho phép hủy khi đơn còn mới
                if (order.Status == "Mới đặt" || order.Status == "Đang chờ duyệt")
                {
                    order.Status = "Đã hủy"; // Cập nhật trạng thái
                    db.SaveChanges();       // Lưu vào CSDL
                }
            }

            // Xử lý xong thì quay lại danh sách
            return RedirectToAction("Index");
        }
    }
}