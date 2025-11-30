using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Webbanhan.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; } // Số lượng

        // Tính thành tiền = Giá x Số lượng
        public decimal TotalPrice
        {
            get { return Quantity * Price; }
        }
    }
}