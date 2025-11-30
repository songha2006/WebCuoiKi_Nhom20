using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Webbanhan.Models; // <-- Chỗ này phải đúng tên Project của mày

namespace Webbanhan.Controllers
{
    public class HomeController : Controller
    {
        // 1. Khai báo kết nối Database (Thiếu cái này là toang)
        ShopBanHangEntities db = new ShopBanHangEntities();


        // Thêm tham số categoryId (kiểu int) để lọc theo hãng
        public ActionResult Index(string searchString, int? categoryId, int? brandId)
        {
            // 1. Lấy danh sách Danh mục để hiển thị ở hàng đầu tiên (Luôn hiện)
            ViewBag.Categories = db.Categories.ToList();

            // 2. Xử lý hiển thị danh sách Hãng (Brands) - Cấp 2
            if (categoryId.HasValue)
            {
                // Nếu người dùng đã chọn một Danh mục cụ thể (ví dụ: Điện thoại)
                // Thì chỉ lấy các Hãng thuộc Danh mục đó thôi (Apple, Samsung...)
                ViewBag.Brands = db.Brands.Where(b => b.CategoryId == categoryId).ToList();

                // Lưu lại ID danh mục đang chọn để tô màu nút và giữ trạng thái cho View
                ViewBag.SelectedCategoryId = categoryId;
            }
            else
            {
                // Nếu chưa chọn Danh mục nào thì không hiện Hãng (cho gọn)
                ViewBag.Brands = null;
            }

            // 3. Bắt đầu truy vấn lọc Sản phẩm
            var products = db.Products.AsQueryable();

            // Ưu tiên lọc theo Hãng (Cấp 2) - Vì chọn Hãng là cụ thể nhất
            if (brandId.HasValue)
            {
                products = products.Where(p => p.BrandId == brandId);
            }
            // Nếu chưa chọn Hãng, thì lọc theo Danh mục (Cấp 1)
            else if (categoryId.HasValue)
            {
                // Logic: Tìm tất cả ID của các Hãng thuộc Danh mục này
                // Ví dụ: Danh mục "Điện thoại" có các hãng con là ID 1, 2, 3
                var brandIds = db.Brands.Where(b => b.CategoryId == categoryId).Select(b => b.Id).ToList();

                // Lấy tất cả sản phẩm có BrandId nằm trong danh sách ID hãng con đó
                products = products.Where(p => p.BrandId.HasValue && brandIds.Contains(p.BrandId.Value));
            }

            // Lọc theo Tên (Tìm kiếm) - Có thể kết hợp với các bộ lọc trên
            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.Name.Contains(searchString));
            }

            // Trả danh sách sản phẩm cuối cùng về View để hiển thị
            return View(products.ToList());
        }
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
        public ActionResult DeliveryInfo()
        {
            ViewBag.Title = "Thông tin giao hàng";
            return View();
        }
        public ActionResult FAQ()
        { 
            ViewBag.Title = "Hỏi đáp & Tư vấn";
            return View();
        }

    }
}