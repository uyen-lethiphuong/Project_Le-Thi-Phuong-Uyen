using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_Le_Thi_Phuong_Uyen.Models;
using Project_Le_Thi_Phuong_Uyen.Data;
namespace Project_Le_Thi_Phuong_Uyen.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ShopContext _context;

        public ProductsController(ShopContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index(string sortOrder, string searchString)
        {
            // 1. Thiết lập tham số sắp xếp (ViewData để view biết đang sort cái gì)
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";
            ViewData["CurrentFilter"] = searchString;

            // 2. Truy vấn dữ liệu cơ bản, lấy dữ liệu đầu vào từ bảng Product
            var products = from p in _context.Product
                           .Include(p => p.Category) // Giữ lại Include Category
                           select p;

            // 3. Xử lý Lọc (Search) - Bước 12 PDF
            if (!String.IsNullOrEmpty(searchString))
            {
                // Thay p.Name bằng tên thuộc tính tên sản phẩm của bạn (ví dụ p.Title)
                products = products.Where(s => s.Name.Contains(searchString));
            }

            // 4. Xử lý Sắp xếp (Sort) - Bước 9 PDF
            switch (sortOrder)
            {
                case "name_desc":
                    products = products.OrderByDescending(s => s.Name);
                    break;
                case "Price":
                    products = products.OrderBy(s => s.Price);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(s => s.Price);
                    break;
                default: // Mặc định sắp xếp theo tên A-Z
                    products = products.OrderBy(s => s.Name);
                    break;
            }

            // Trả về kết quả (Dùng AsNoTracking cho hiệu năng như PDF khuyên)
            return View(await products.AsNoTracking().ToListAsync());
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Product
               .Include(p => p.Category) // Load danh mục
              .Include(p => p.Reviews)  // Load danh sách review (Tương ứng bước 5 PDF)
              .ThenInclude(r => r.Customer) // Load tên khách hàng đã review
            .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            ViewData["CategoryID"] = new SelectList(_context.Set<Category>(), "ID", "Name");
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Price,Description,CategoryID")] Product product) // Bỏ ID khỏi Bind
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Add(product);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateException /* ex */)
            {
                // Ghi lỗi model state (Giống lab)
                ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
            }
            ViewData["CategoryID"] = new SelectList(_context.Set<Category>(), "ID", "Name", product.CategoryID);//Dòng này BẮT BUỘC để cái Dropdown Category không bị lỗi khi load lại trang
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Product.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewData["CategoryID"] = new SelectList(_context.Set<Category>(), "ID", "Name", product.CategoryID); // để khách bấm vào http product có thể chọn tên Category thay vì ID
            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost, ActionName("Edit")] // Sử dụng ActionName để tránh trùng tên phương thức,  Đổi từ Edit thành EditPost nhưng thêm [ActionName("Edit")] để URL vẫn là /Edit/5.
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPost(int? id) //Code cũ dùng [Bind(...)] Product product (nhận toàn bộ object). Code mới tìm object cũ trong database trước (productToUpdate), sau đó mới cập nhật từng trường cụ thể vào nó (TryUpdateModelAsync). Đây là yêu cầu cốt lõi của bài Lab.
        {
            if (id == null)
            {
                return NotFound();
            }

            // 1. Tìm sản phẩm trong database trước
            var productToUpdate = await _context.Product.FirstOrDefaultAsync(s => s.ID == id);

            if (productToUpdate == null)
            {
                return NotFound();
            }

            // 2. Cố gắng update chỉ những trường cho phép (Name, Price, Description, CategoryID)
            // Lưu ý: Không update ID vì nó là khóa chính
            if (await TryUpdateModelAsync<Product>(
                productToUpdate,
                "",
                p => p.Name, p => p.Price, p => p.Description, p => p.CategoryID))
            {
                try
                {
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException /* ex */)
                {
                    // Ghi lỗi nếu không lưu được vào database
                    ModelState.AddModelError("", "Unable to save changes. " +
                        "Try again, and if the problem persists, see your system administrator.");
                }
            }

            // 3. Nếu lỗi, load lại dropdown Category để hiển thị lại form
            ViewData["CategoryID"] = new SelectList(_context.Set<Category>(), "ID", "Name", productToUpdate.CategoryID);
            return View(productToUpdate);//
        }
 

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Product
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Product.FindAsync(id);
            if (product != null)
            {
                _context.Product.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Product.Any(e => e.ID == id);
        }
    }
}
