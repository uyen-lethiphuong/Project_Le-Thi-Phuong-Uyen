namespace Project_Le_Thi_Phuong_Uyen.Models
{
    public class Customer
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public DateTime BirthDate { get; set; }
        public string PhoneNumber { get; set; }

        public ICollection<Order>? Orders { get; set; }
        // Để có thể truy vấn: Khách hàng này đã viết những review nào?
        public ICollection<Review>? Reviews { get; set; }
    }
}