using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;



namespace Project_Le_Thi_Phuong_Uyen.Models
{
    public class OrderDetail
    {
        public int ID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18, 2)")] // Định dạng tiền tệ
        public decimal UnitPrice { get; set; }

        public Order? Order { get; set; } // khóa ngoại tới Order
        public Product? Product { get; set; }
    }
}
