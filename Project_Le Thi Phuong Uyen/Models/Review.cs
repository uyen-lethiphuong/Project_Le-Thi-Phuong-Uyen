using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;



namespace Project_Le_Thi_Phuong_Uyen.Models
{
    public class Review
    {
        public int ID { get; set; }

        // Nội dung bình luận (Dùng cái này để chạy ML.NET sau này)
        public string? Comment { get; set; }

        // Điểm đánh giá (1-5 sao)
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }
        public DateTime ReviewDate { get; set; }

        // Khóa ngoại: Review này thuộc về sản phẩm nào?
        [Display(Name = "Product")] // <--- Thêm dòng này để đổi tên hiển thị
        public int ProductID { get; set; }
        public Product? Product { get; set; }

        // Khóa ngoại: Ai là người bình luận?
        [Display(Name = "Customer")] // <--- Thêm dòng này để đổi tên hiển thị, trên trang web hiện là NAme thay vì NameID
        public int? CustomerID { get; set; }
        public Customer? Customer { get; set; }
        // --- THÊM DÒNG NÀY ---
        // Để lưu kết quả AI: "Positive" hoặc "Negative"
        public string? SentimentLabel { get; set; }
    }
}
