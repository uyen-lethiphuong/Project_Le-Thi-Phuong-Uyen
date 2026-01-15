using Grpc.Core;
using Project_Le_Thi_Phuong_Uyen.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;
using DataAccess = Project_Le_Thi_Phuong_Uyen.Data;
using ModelAccess = Project_Le_Thi_Phuong_Uyen.Models;
using Microsoft.EntityFrameworkCore; // Đảm bảo có dòng này để dùng .Include

namespace GrpcCustomersService.Services
{
    public class GrpcCategoryService : CategoryService.CategoryServiceBase
    {
        private DataAccess.ShopContext db = null;

        public GrpcCategoryService(DataAccess.ShopContext db)
        {
            this.db = db;
        }

        // 1. LẤY DANH SÁCH (GET ALL)
        public override Task<CategoryList> GetAll(EmptyCategory empty, ServerCallContext context)
        {
            CategoryList pl = new CategoryList();
            var query = from cat in db.Category
                        select new Category()
                        {
                            Id = cat.ID,
                            Name = cat.Name
                        };
            pl.Item.AddRange(query.ToArray());
            return Task.FromResult(pl);
        }
        public override Task<Category> Get(CategoryId requestData, ServerCallContext context)
        {
            // Tìm category kèm theo danh sách sản phẩm của nó
            var data = db.Category
                         .Include(c => c.Products)
                         .FirstOrDefault(c => c.ID == requestData.Id);

            if (data == null) return Task.FromResult(new Category());

            Category emp = new Category()
            {
                Id = data.ID,
                Name = data.Name
            };

            // Đổ danh sách tên sản phẩm vào gRPC Model
            if (data.Products != null)
            {
                emp.ProductNames.AddRange(data.Products.Select(p => p.Name).ToList());
            }

            return Task.FromResult(emp);
        }

        // 3. THÊM MỚI (INSERT)
        public override Task<EmptyCategory> Insert(Category requestData, ServerCallContext context)
        {
            db.Category.Add(new ModelAccess.Category
            {
                Name = requestData.Name
            });
            db.SaveChanges();
            return Task.FromResult(new EmptyCategory());
        }
        public override Task<Category> Update(Category requestData, ServerCallContext context)
        {
            // 1. Tìm category trong Database
            var data = db.Category.Find(requestData.Id);

            if (data != null)
            {
                // 2. Cập nhật tên mới
                data.Name = requestData.Name;

                // 3. Lưu vào Database
                db.SaveChanges();

                // 4. Trả về đối tượng Category đã được cập nhật (BẮT BUỘC RETURN)
                return Task.FromResult(new Category
                {
                    Id = data.ID,
                    Name = data.Name
                });
            }

            // Trường hợp không tìm thấy dữ liệu, trả về một object Category trống 
            // để tránh crash ứng dụng
            return Task.FromResult(new Category());
        }

        // 4. XÓA (DELETE)
        public override Task<EmptyCategory> Delete(CategoryId requestData, ServerCallContext context)
        {
            var data = db.Category.Find(requestData.Id);
            {
                // --- PHẢI THÊM ĐOẠN KIỂM TRA NÀY ---
                if (data != null)
                {
                    db.Category.Remove(data);
                    db.SaveChanges();
                }
                // ------------------------------------

                return Task.FromResult(new EmptyCategory());
            }
        }
            
        }
        
    }
