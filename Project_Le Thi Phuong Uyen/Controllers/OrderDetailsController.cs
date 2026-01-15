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
    public class OrderDetailsController : Controller
    {
        private readonly ShopContext _context;

        public OrderDetailsController(ShopContext context)
        {
            _context = context;
        }

        // GET: OrderDetails
        public async Task<IActionResult> Index()
        {
            var shopContext = _context.OrderDetail.Include(o => o.Order).Include(o => o.Product);
            return View(await shopContext.ToListAsync());
        }

        // GET: OrderDetails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderDetail = await _context.OrderDetail
                .Include(o => o.Order)
                .Include(o => o.Product)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (orderDetail == null)
            {
                return NotFound();
            }

            return View(orderDetail);
        }

        // GET: OrderDetails/Create
        public IActionResult Create(int? orderId)
        {
            // Nếu có orderId truyền sang từ trang Details
            if (orderId.HasValue)
            {
                // Chọn sẵn OrderID trong Dropdown
                ViewData["OrderID"] = new SelectList(_context.Order, "ID", "ID", orderId);
            }
            else
            {
                // Nếu không có thì để mặc định
                ViewData["OrderID"] = new SelectList(_context.Order, "ID", "ID");
            }

            ViewData["ProductID"] = new SelectList(_context.Product, "ID", "Name");
            return View();
        }

        // POST: OrderDetails/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,OrderID,ProductID,Quantity")] OrderDetail orderDetail)
        {
            if (ModelState.IsValid)
            {
                var product = await _context.Product.FindAsync(orderDetail.ProductID); //// 1. Tìm thông tin sản phẩm dựa trên ProductID người dùng chọn

                // 2. Nếu tìm thấy sản phẩm, lấy giá của nó gán vào đơn hàng
                if (product != null)
                {
                    // Lưu ý: Kiểm tra xem bên Model Product của bạn tên là Price hay UnitPrice
                    orderDetail.UnitPrice = product.Price;
                }
                _context.Add(orderDetail);
                await _context.SaveChangesAsync();
                // --- SỬA ĐOẠN NÀY ---
                // Thay vì về Index, hãy quay lại trang Details của Order vừa rồi
                return RedirectToAction("Details", "Orders", new { id = orderDetail.OrderID });
            }
            ViewData["OrderID"] = new SelectList(_context.Order, "ID", "ID", orderDetail.OrderID);
            ViewData["ProductID"] = new SelectList(_context.Product, "ID", "ID", orderDetail.ProductID);
            return View(orderDetail);
        }

        // GET: OrderDetails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderDetail = await _context.OrderDetail.FindAsync(id);
            if (orderDetail == null)
            {
                return NotFound();
            }
            ViewData["OrderID"] = new SelectList(_context.Order, "ID", "ID", orderDetail.OrderID);
            ViewData["ProductID"] = new SelectList(_context.Product, "ID", "ID", orderDetail.ProductID);
            return View(orderDetail);
        }

        // POST: OrderDetails/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,OrderID,ProductID,Quantity")] OrderDetail orderDetail)
        {
            if (id != orderDetail.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(orderDetail);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderDetailExists(orderDetail.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["OrderID"] = new SelectList(_context.Order, "ID", "ID", orderDetail.OrderID);
            ViewData["ProductID"] = new SelectList(_context.Product, "ID", "ID", orderDetail.ProductID);
            return View(orderDetail);
        }

        // GET: OrderDetails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderDetail = await _context.OrderDetail
                .Include(o => o.Order)
                .Include(o => o.Product)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (orderDetail == null)
            {
                return NotFound();
            }

            return View(orderDetail);
        }

        // POST: OrderDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var orderDetail = await _context.OrderDetail.FindAsync(id);
            if (orderDetail != null)
            {
                _context.OrderDetail.Remove(orderDetail);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderDetailExists(int id)
        {
            return _context.OrderDetail.Any(e => e.ID == id);
        }
    }
}
