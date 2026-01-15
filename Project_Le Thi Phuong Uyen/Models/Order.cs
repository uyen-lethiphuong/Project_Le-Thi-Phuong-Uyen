using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks; 



namespace Project_Le_Thi_Phuong_Uyen.Models
{
    public class Order
    {
        public int ID { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ShippedDate { get; set; } // ngày giao hàng có thể null
        public decimal TotalAmount { get; set; }

        // Khóa ngoại tới Customer
        public int? CustomerID { get; set; }
        public Customer? Customer { get; set; }

        public ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
