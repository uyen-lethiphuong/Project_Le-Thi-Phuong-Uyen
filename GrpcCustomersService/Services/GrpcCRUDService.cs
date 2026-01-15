using Grpc.Core;
using static System.Runtime.InteropServices.JavaScript.JSType;
using DataAccess = Project_Le_Thi_Phuong_Uyen.Data;
using ModelAccess = Project_Le_Thi_Phuong_Uyen.Models; 


namespace GrpcCustomersService.Services
{
    public class GrpcCRUDService : CustomerService.CustomerServiceBase
    {
        private DataAccess.ShopContext db = null;

        public GrpcCRUDService(DataAccess.ShopContext db)
        {
            this.db = db;
        }

        // 1. LẤY DANH SÁCH (GET ALL)
        public override Task<CustomerList> GetAll(Empty empty, ServerCallContext context)
        {

            CustomerList pl = new CustomerList();
            var query = from cust in db.Customer
                        select new Customer()
                        {
                            Id = cust.ID,
                            FullName = cust.FullName,
                            Address = cust.Address,
                            BirthDate = cust.BirthDate.ToString("yyyy-MM-dd"),
                            Email = cust.Email,
                            PhoneNumber = cust.PhoneNumber
    
        };
            pl.Item.AddRange(query.ToArray());
            return Task.FromResult(pl);
        }
        // 2. LẤY 1 KHÁCH HÀNG (GET BY ID)  // 2. Lấy 1 người (Dùng cho Detail và Delete, Edit)
        public override Task<Customer> Get(CustomerId requestData, ServerCallContext context)
        {// requestData.Id: Lấy từ Client gửi lên (chuẩn gRPC)
            var data = db.Customer.Find(requestData.Id);

            if (data == null)
            {
                // Trả về đối tượng rỗng nếu không tìm thấy để tránh lỗi
                return Task.FromResult(new Customer());
            }

            // "data" là kết quả tìm được từ Database
            Customer emp = new Customer()
            {
                Id = data.ID,           // Mapping: Id <= ID
                FullName = data.FullName,
                Address = data.Address,
                BirthDate = data.BirthDate.ToString("yyyy-MM-dd"),
                Email = data.Email,
                PhoneNumber = data.PhoneNumber
            };

            return Task.FromResult(emp);
        }


        // 3. THÊM MỚI (INSERT)
        public override Task<Empty> Insert(Customer requestData, ServerCallContext
context)
        {
            db.Customer.Add(new ModelAccess.Customer
            {
                FullName = requestData.FullName,
                Address = requestData.Address,
                BirthDate = DateTime.Parse(requestData.BirthDate),
                Email = requestData.Email,
                PhoneNumber = requestData.PhoneNumber
            });
            db.SaveChanges();
            return Task.FromResult(new Empty());
        }
    

        // 4. XÓA (DELETE)
        public override Task<Empty> Delete(CustomerId requestData, ServerCallContext context)
        {
            var data = db.Customer.Find(requestData.Id);

            if (data != null)
            {
                db.Customer.Remove(data);
                db.SaveChanges();
            }

            return Task.FromResult(new Empty());
        }
        // --- 5. CẬP NHẬT (UPDATE - SARCINA) ---
        public override Task<Customer> Update(Customer requestData, ServerCallContext context)
        {
            // Tìm đối tượng trong DB
            var data = db.Customer.Find(requestData.Id);
            if (data != null)
            {
                // Cập nhật thông tin mới
                data.FullName = requestData.FullName;
                data.Address = requestData.Address;
                data.BirthDate = DateTime.Parse(requestData.BirthDate);
                data.Email = requestData.Email;
                data.PhoneNumber = requestData.PhoneNumber;

                // Lưu thay đổi
                db.SaveChanges();
            }

            return Task.FromResult(requestData);
        }
    }
}