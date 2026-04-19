using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;

namespace WebApp.API.Services.IServices
{
    public interface IFeedbackService
    {
        Task<PagedList<FeedbackDto>> GetFeedbacks(FeedbackParams feedbackParams);
        Task<PagedList<FeedbackDto>> GetFeedbacksByUserIds(List<int?> lineCodes, List<string> userIds, FeedbackParams feedbackParams);
        Task<PagedList<FeedbackDto>> GetFeedbacksByUserId(string userId, FeedbackParams feedbackParams);
        Task<Feedback> GetFeedback(int id);
        void Add(Feedback feedback);
        void Update(Feedback feedback);
        void Delete(int id);
    }
}
