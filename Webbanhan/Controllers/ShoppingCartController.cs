using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Webbanhan.Models;

namespace Webbanhan.Controllers
{
    public class ShoppingCartController : Controller
    {
        private ShopBanHangEntities db = new ShopBanHangEntities();

        // 1. Lấy giỏ hàng hiện tại
        public List<CartItem> GetCart()
        {
            List<CartItem> cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        // 2. Thêm sản phẩm vào giỏ (ĐÃ SỬA LOGIC LẤY GIÁ GIẢM)
        public ActionResult AddToCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            var product = db.Products.Find(id);

            if (product == null) return HttpNotFound();

            // --- LOGIC: LẤY GIÁ KHUYẾN MÃI NẾU CÓ ---
            decimal price = product.Price;
            if (product.PromotionPrice != null && product.PromotionPrice > 0 && product.PromotionPrice < product.Price)
            {
                price = product.PromotionPrice.Value;
            }
            // -----------------------------------------

            if (item != null)
            {
                item.Quantity++;
                item.Price = price; // Cập nhật lại giá mới nhất luôn (để fix lỗi giá cũ)
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductImage = product.ImageUrl,
                    Price = price, // Lưu giá đã giảm
                    Quantity = 1
                });
            }
            return RedirectToAction("Index");
        }

        // 3. Hiển thị giỏ hàng (ĐÃ SỬA: TỰ ĐỘNG CẬP NHẬT GIÁ)
        public ActionResult Index()
        {
            var cart = GetCart();

            // --- BÙA CHÚ FIX LỖI: Cập nhật lại giá cho toàn bộ giỏ hàng ---
            // (Giúp fix trường hợp hàng đã nằm trong giỏ từ trước khi giảm giá)
            foreach (var item in cart)
            {
                var p = db.Products.Find(item.ProductId);
                if (p != null)
                {
                    decimal finalPrice = p.Price;
                    if (p.PromotionPrice != null && p.PromotionPrice > 0 && p.PromotionPrice < p.Price)
                    {
                        finalPrice = p.PromotionPrice.Value;
                    }
                    item.Price = finalPrice; // Ép lại giá mới
                }
            }
            Session["Cart"] = cart; // Lưu lại thay đổi
            // ----------------------------------------------------------

            ViewBag.TotalAmount = cart.Sum(c => c.TotalPrice);
            return View(cart);
        }

        // 4. Xóa sản phẩm
        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                cart.Remove(item);
            }
            return RedirectToAction("Index");
        }

        // 5. Đếm số lượng
        public int TotalQuantityInCart()
        {
            var cart = GetCart();
            if (cart == null || !cart.Any()) return 0;
            return cart.Sum(item => item.Quantity);
        }

        // 6. Cập nhật số lượng
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                item.Quantity = quantity;
                if (item.Quantity <= 0) cart.Remove(item);
            }
            return RedirectToAction("Index");
        }

        // 7. Xác nhận đặt hàng (COD)
        public ActionResult ConfirmOrder()
        {
            var sessionUser = Session["User"] as Webbanhan.Models.User;
            if (sessionUser == null) return RedirectToAction("Login", "Account");

            var cart = Session["Cart"] as List<Webbanhan.Models.CartItem>;
            if (cart == null || cart.Count == 0) return RedirectToAction("Index", "ShoppingCart");

            Order newOrder = new Order();
            newOrder.UserId = sessionUser.Id;
            newOrder.OrderDate = DateTime.Now;

            // Tính lại tổng tiền lần cuối cho chắc ăn
            newOrder.TotalAmount = (decimal)cart.Sum(x => x.Quantity * x.Price);
            newOrder.Status = "Mới đặt";

            db.Orders.Add(newOrder);
            db.SaveChanges();

            foreach (var item in cart)
            {
                OrderDetail detail = new OrderDetail();
                detail.OrderId = newOrder.Id;
                detail.ProductId = item.ProductId;
                detail.Quantity = item.Quantity;
                detail.Price = item.Price; // Giá này đã là giá giảm nhờ hàm Index ở trên
                db.OrderDetails.Add(detail);
            }
            db.SaveChanges();

            Session["Cart"] = null;
            return RedirectToAction("Index", "Order");
        }

        // 8. Xác nhận chuyển khoản
        public ActionResult ConfirmBankTransfer()
        {
            var sessionUser = Session["User"] as Webbanhan.Models.User;
            if (sessionUser == null) return RedirectToAction("Login", "Account");

            var cart = Session["Cart"] as List<Webbanhan.Models.CartItem>;
            if (cart == null || cart.Count == 0) return RedirectToAction("Index", "ShoppingCart");

            Order newOrder = new Order();
            newOrder.UserId = sessionUser.Id;
            newOrder.OrderDate = DateTime.Now;
            newOrder.TotalAmount = (decimal)cart.Sum(x => x.Quantity * x.Price);
            newOrder.Status = "Đang chờ duyệt";

            db.Orders.Add(newOrder);
            db.SaveChanges();

            foreach (var item in cart)
            {
                OrderDetail detail = new OrderDetail();
                detail.OrderId = newOrder.Id;
                detail.ProductId = item.ProductId;
                detail.Quantity = item.Quantity;
                detail.Price = item.Price;
                db.OrderDetails.Add(detail);
            }
            db.SaveChanges();

            Session["Cart"] = null;
            return RedirectToAction("Index", "Order");
        }
    }
}