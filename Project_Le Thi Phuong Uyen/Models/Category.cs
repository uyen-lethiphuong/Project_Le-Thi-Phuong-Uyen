using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Project_Le_Thi_Phuong_Uyen.Models
{
    public class Category
    {
        public int ID { get; set; }
        public string Name { get; set; }
        // Một danh mục có nhiều sản phẩm
        public ICollection<Product>? Products { get; set; }
    }

}
