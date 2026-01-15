using Microsoft.AspNetCore.Mvc;
using Project_Le_Thi_Phuong_Uyen.Models;
using Project_Le_Thi_Phuong_Uyen.Services;
using System.Threading.Tasks;
using Project_Le_Thi_Phuong_Uyen.Data;

namespace Project_Le_Thi_Phuong_Uyen.Controllers
{
    public class SentimentPredictionController : Controller
    {
        // Khai báo biến để chứa Service
        private readonly ISentimentService _sentimentService;

        // Tiêm (Inject) Service vào Controller
        public SentimentPredictionController(ISentimentService sentimentService)
        {
            _sentimentService = sentimentService;
        }

        // GET: Chạy khi người dùng gõ URL hoặc click vào menu
        [HttpGet]
        public IActionResult Index()
        {
            // Tạo một model rỗng để truyền sang View
            var model = new SentimentViewModel();
            return View(model);
        }

        // POST: Chạy khi người dùng bấm nút "Predict" trên form
        [HttpPost]
        public async Task<IActionResult> Index(SentimentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            // Chuyển đổi từ ViewModel (giao diện) sang InputModel (API)
            var input = new SentimentInput
            {
                Reviews = model.Reviews
            };

            // Gọi Service để lấy dự đoán (đoạn này sẽ chờ API trả lời)
            var prediction = await _sentimentService.PredictAsync(input);
            // Gán kết quả nhận được vào model để hiển thị lại cho người dùng
            model.PredictedSentiment = prediction;

            // Trả về View kèm theo model đã có kết quả
            return View(model);
        }
    }
}
