using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Project_Le_Thi_Phuong_Uyen.Models;
using System.Text.Json.Serialization;


namespace Project_Le_Thi_Phuong_Uyen.Services
{
   public class SentimentService : ISentimentService    // Class này thực hiện "bản hợp đồng" ISentimentPredictionService
    {
        private readonly HttpClient _httpClient; // Phải có HttpClient

        // Tiêm HttpClient vào (đã được cấu hình ở Program.cs) // Constructor: Nhận HttpClient đã được cấu hình bên Program.cs
        public SentimentService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> PredictAsync(SentimentInput input) // Sửa: Nhận vào SentimentInput thay vì string
        {
            // 1. Không cần tạo mới biến input nữa vì nó đã được truyền vào từ tham số
            // var input = new SentimentInput { Reviews = comment }; <-- Xóa dòng này đi

            // 2. Gọi API (Gửi input đi) Ý nghĩa: Bạn đang gửi một yêu cầu HTTP qua mạng đến project Web API. 
            var response = await _httpClient.PostAsJsonAsync("/predict", input);   // không hề gọi trực tiếp file Model trong MVC. Đây chính là mấu chốt để phân biệt giữa "tích hợp thư viện" (cách sai) và "gọi dịch vụ REST" (cách đúng).

            // Nếu lỗi thì báo lỗi
            response.EnsureSuccessStatusCode();

            // 3. Đọc kết quả trả về
            var result = await response.Content.ReadFromJsonAsync<SentimentResponse>();

            return result?.PredictedLabel;
        }

        // Class nhỏ này dùng để hứng JSON trả về từ API
        // JSON thường có dạng: { "prediction": "Positive", "score": ... }
        private class SentimentResponse  // Class nhỏ nội bộ (Internal Class) để hứng đúng định dạng JSON từ API
        {
            [JsonPropertyName("predictedLabel")]  // Tên biến này phải khớp với trường trong JSON của Swagger (thường là 'prediction')
            public string PredictedLabel { get; set; }
        }
    }
}
