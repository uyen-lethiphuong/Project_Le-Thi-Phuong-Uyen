using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;



namespace Project_Le_Thi_Phuong_Uyen.Models
{
    public class Product
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        [Display(Name = "Product Description")]
        public string?Description { get; set; }

        // Khóa ngoại tới Category
        public int? CategoryID { get; set; }
        public Category? Category { get; set; }

        // Một sản phẩm có thể nằm trong nhiều chi tiết đơn hàng
        public ICollection<OrderDetail>? OrderDetails { get; set; }
        public ICollection<Review>? Reviews { get; set; }  // tạo quan hệ với Review
    }
}
