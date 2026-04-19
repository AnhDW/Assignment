using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public FeedbackService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Add(Feedback feedback)
        {
            _context.Feedbacks.Add(feedback);
        }

        public void Delete(int id)
        {
            _context.Feedbacks.Remove(_context.Feedbacks.Find(id)!);
        }

        public async Task<Feedback> GetFeedback(int id)
        {
            return (await _context.Feedbacks.FindAsync(id))!;
        }

        public async Task<PagedList<FeedbackDto>> GetFeedbacks(FeedbackParams feedbackParams)
        {
            var feedbacks = _context.Feedbacks.AsNoTracking().OrderByDescending(x=>x.CreateAt).AsQueryable();

            return await PagedList<FeedbackDto>.CreateAsync(
                feedbacks.ProjectTo<FeedbackDto>(_mapper.ConfigurationProvider),
                feedbackParams.PageNumber,
                feedbackParams.PageSize);
        }

        public async Task<PagedList<FeedbackDto>> GetFeedbacksByUserId(string userId, FeedbackParams feedbackParams)
        {
            var feedback = _context.Feedbacks.AsNoTracking().OrderByDescending(x => x.CreateAt).AsQueryable();

            feedback = feedback.Where(x => x.UserId == userId);

            return await PagedList<FeedbackDto>.CreateAsync(
                feedback.ProjectTo<FeedbackDto>(_mapper.ConfigurationProvider),
                feedbackParams.PageNumber,
                feedbackParams.PageSize);
        }

        public async Task<PagedList<FeedbackDto>> GetFeedbacksByUserIds(List<int?> lineCodes, List<string> userIds, FeedbackParams feedbackParams)
        {
            var feedbacks = await _context.Feedbacks.OrderByDescending(x => x.CreateAt).ToListAsync();

            feedbacks = feedbacks.Where(x => userIds.Contains(x.UserId) || lineCodes.Contains(x.LineCode)).ToList();
            return await PagedList<FeedbackDto>.CreateAsync(
                feedbacks.AsQueryable().AsNoTracking().ProjectTo<FeedbackDto>(_mapper.ConfigurationProvider),
                feedbackParams.PageNumber,
                feedbackParams.PageSize);
        }

        public void Update(Feedback feedback)
        {
            _context.Feedbacks.Update(feedback);
        }
    }
}
