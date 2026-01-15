namespace Project_Le_Thi_Phuong_Uyen.Models
{
    public class SentimentInput
    {
        // Thêm = "" để khởi tạo giá trị rỗng, tránh cảnh báo null
        public string Reviews { get; set; } = "";
        //  // Đây là cái mà API đang chờ (giống cột Input trong file CSV) Nội dung bình luận
    }
}
