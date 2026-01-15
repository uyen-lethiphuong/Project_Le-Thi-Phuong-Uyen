using Grpc.Net.Client;
using GrpcCustomersService; // Sử dụng model từ đây
using Microsoft.AspNetCore.Mvc;

namespace Project_Le_Thi_Phuong_Uyen.Controllers
{
    public class CategoriesGrpcController : Controller
    {
        private readonly GrpcChannel channel;

        public CategoriesGrpcController()
        {
            // Port này phải khớp với project gRPC của bạn (ví dụ 7062 hoặc 5001)
            channel = GrpcChannel.ForAddress("https://localhost:7062");
        }

        // 1. INDEX
        [HttpGet]
        public IActionResult Index()
        {
            var client = new CategoryService.CategoryServiceClient(channel);
            // Gọi GetAll và trả về CategoryList (giống trang 6 PDF)
            CategoryList catList = client.GetAll(new EmptyCategory());
            return View(catList);
        }

        // 2. CREATE (GET)
        public IActionResult Create()
        {
            return View();
        }

        // 2. CREATE (POST) - Viết y hệt ảnh cô giáo hướng dẫn
        [HttpPost]
        public IActionResult Create(Project_Le_Thi_Phuong_Uyen.Models.Category category)
        {
            if (ModelState.IsValid)
            {
                var client = new CategoryService.CategoryServiceClient(channel);

                // Chuyển đổi từ Model Database sang Model gRPC (Mapping)
                // Đây là bước bắt buộc vì View của bạn dùng Model Database
                var grpcCat = new GrpcCustomersService.Category
                {
                    Name = category.Name
                };

                // Dòng này bây giờ trông y hệt code cô giáo ở trang 6
                var createdCategory = client.Insert(grpcCat);

                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // 1. GET: Lấy dữ liệu từ gRPC và chuyển sang MVC Model để hiện lên View
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var client = new CategoryService.CategoryServiceClient(channel);

            // Gọi gRPC Server lấy dữ liệu
            var grpcCat = client.Get(new CategoryId() { Id = (int)id });

            if (grpcCat == null) return NotFound();

            // Mapping từ gRPC Model sang MVC Model
            var model = new Project_Le_Thi_Phuong_Uyen.Models.Category
            {
                ID = grpcCat.Id,
                Name = grpcCat.Name,
            };

            return View(model);
        }

        // 2. POST: Nhận MVC Model từ View, kiểm tra Validation và gửi sang gRPC Server
        [HttpPost]
        public IActionResult Edit(Project_Le_Thi_Phuong_Uyen.Models.Category category)
        {
            if (ModelState.IsValid)
            {
                var client = new CategoryService.CategoryServiceClient(channel);

                // Mapping ngược lại từ MVC Model sang gRPC Model để gửi đi
                var grpcUpdate = new GrpcCustomersService.Category
                {
                    Id = category.ID,
                    Name = category.Name
                };

                // Gọi hàm Update của gRPC
                client.Update(grpcUpdate);

                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }
        // 5. DELETE (GET) - Giống hệt trang 10 PDF
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var client = new CategoryService.CategoryServiceClient(channel);
            var category = client.Get(new CategoryId() { Id = (int)id });

            if (category == null) return NotFound();

            return View(category);
        }

        // 6. DELETE (POST) - Giống hệt trang 11 PDF
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var client = new CategoryService.CategoryServiceClient(channel);

            // Gọi hàm Delete của gRPC
            client.Delete(new CategoryId() { Id = id });

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var client = new CategoryService.CategoryServiceClient(channel);

            // Gọi gRPC lấy thông tin chi tiết (đã bao gồm list sản phẩm từ bước 2)
            var category = client.Get(new CategoryId() { Id = (int)id });

            if (category == null) return NotFound();

            return View(category); // Dùng thẳng model gRPC
        }
    }
}