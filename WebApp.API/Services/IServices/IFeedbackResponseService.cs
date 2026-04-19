using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;

namespace WebApp.API.Services.IServices
{
    public interface IFeedbackResponseService
    {
        Task<PagedList<FeedbackResponseDto>> GetFeedbackResponses(FeedbackResponseParams feedbackResponseParams);
        Task<PagedList<FeedbackResponseDto>> GetChildrenFeedbackResponses(int parentResponseId, ChildrenFeedbackResponseParams childrenFeedbackResponseParams);
        Task<List<FeedbackResponse>> GetFeedbackResponses(int parentResponseId);
        Task<List<FeedbackResponse>> GetFeedbackResponsesByFeedback(int feedbackId);
        Task<FeedbackResponse> GetFeedbackResponse(int id);
        void Add(FeedbackResponse feedbackResponse);
        void Update(FeedbackResponse feedbackResponse);
        void Delete(int id);
    }
}
