using Grpc.Net.Client;
using GrpcCustomersService;
using Microsoft.AspNetCore.Mvc;
using Project_Le_Thi_Phuong_Uyen.Models; // Đảm bảo có namespace Models

namespace Project_Le_Thi_Phuong_Uyen.Controllers
{
    public class CustomersGrpcController : Controller
    {
        private readonly GrpcChannel channel;

        public CustomersGrpcController()
        {
            // Port của Server gRPC
            channel = GrpcChannel.ForAddress("https://localhost:7062");
        }

        // 1. INDEX: Hiển thị danh sách (Dùng Model gRPC)
        [HttpGet]
        public IActionResult Index()
        {
            var client = new CustomerService.CustomerServiceClient(channel);

            // Gọi gRPC lấy danh sách
            CustomerList cust = client.GetAll(new Empty());

            return View(cust);
        }

        // 2. CREATE (GET): Hiển thị form thêm mới
        public IActionResult Create()
        {
            return View();
        }

        // 2. CREATE (POST): Xử lý thêm mới (Dùng Model MVC để validate)
        [HttpPost]
        public IActionResult Create(Project_Le_Thi_Phuong_Uyen.Models.Customer customer)
        {
            if (ModelState.IsValid)
            {
                var client = new CustomerService.CustomerServiceClient(channel);

                // --- MAPPING: Chuyển từ MVC Model -> gRPC Model ---
                var grpcCustomer = new GrpcCustomersService.Customer
                {
                    // Create không cần ID (tự tăng)
                    FullName = customer.FullName,
                    Address = customer.Address,
                    Email = customer.Email,
                    PhoneNumber = customer.PhoneNumber,
                    // Chuyển ngày tháng sang string
                    BirthDate = customer.BirthDate.ToString("yyyy-MM-dd")
                };

                // Gọi hàm Insert của gRPC
                var createdCustomer = client.Insert(grpcCustomer);

                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // 3. DELETE (GET): Hiển thị xác nhận xóa (Dùng Model gRPC)
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var client = new CustomerService.CustomerServiceClient(channel);

            // Lấy thông tin khách hàng cần xóa để hiện lên View
            GrpcCustomersService.Customer customer = client.Get(new CustomerId() { Id = (int)id });

            if (customer == null) return NotFound();

            return View(customer);
        }

        // 3. DELETE (POST): Thực hiện xóa
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var client = new CustomerService.CustomerServiceClient(channel);

            // Gọi hàm Delete của gRPC
            Empty response = client.Delete(new CustomerId() { Id = id });

            return RedirectToAction(nameof(Index));
        }

        // 4. EDIT (GET): Lấy dữ liệu lên form sửa
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var client = new CustomerService.CustomerServiceClient(channel);

            try
            {
                // Lấy dữ liệu từ gRPC
                var grpcData = client.Get(new CustomerId { Id = (int)id });

                // --- MAPPING: Chuyển từ gRPC Model -> MVC Model (để hiện lên View Edit) ---
                var mvcModel = new Project_Le_Thi_Phuong_Uyen.Models.Customer
                {
                    ID = grpcData.Id,
                    FullName = grpcData.FullName,
                    Address = grpcData.Address,
                    Email = grpcData.Email,
                    PhoneNumber = grpcData.PhoneNumber,
                    // Xử lý ngày tháng an toàn
                    BirthDate = string.IsNullOrEmpty(grpcData.BirthDate)
                                ? DateTime.Now
                                : DateTime.Parse(grpcData.BirthDate)
                };

                return View(mvcModel);
            }
            catch
            {
                return NotFound();
            }
        }

        // 4. EDIT (POST): Thực hiện cập nhật
        [HttpPost]
        public IActionResult Edit(int id, Project_Le_Thi_Phuong_Uyen.Models.Customer customer)
        {
            if (id != customer.ID) return NotFound();

            if (ModelState.IsValid)
            {
                var client = new CustomerService.CustomerServiceClient(channel);

                // --- MAPPING: Chuyển từ MVC Model -> gRPC Model ---
                var grpcCustomer = new GrpcCustomersService.Customer
                {
                    Id = customer.ID, // Edit BẮT BUỘC phải có ID
                    FullName = customer.FullName,
                    Address = customer.Address,
                    Email = customer.Email,
                    PhoneNumber = customer.PhoneNumber,
                    BirthDate = customer.BirthDate.ToString("yyyy-MM-dd")
                };

                // Gọi hàm Update của gRPC
                try
                {
                    client.Update(grpcCustomer);
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("", "Lỗi cập nhật bên Server");
                }
            }
            return View(customer);
        }

        // 5. DETAILS: Xem chi tiết (Dùng Model gRPC)
        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var client = new CustomerService.CustomerServiceClient(channel);

            try
            {
                // Gọi sang Server để lấy thông tin
                var customer = client.Get(new CustomerId { Id = (int)id });

                // Truyền thẳng object gRPC sang View Details
                return View(customer);
            }
            catch
            {
                return NotFound();
            }
        }
    }
}