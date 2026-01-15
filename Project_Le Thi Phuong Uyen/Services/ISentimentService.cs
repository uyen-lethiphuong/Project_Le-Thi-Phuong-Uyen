using System.Threading.Tasks;
using Project_Le_Thi_Phuong_Uyen.Models;

namespace Project_Le_Thi_Phuong_Uyen.Services
{
    public interface ISentimentService
    {
        // We unify the method name here
        Task<string> PredictAsync(SentimentInput input);
    }
}