using AutoMapper;
using AutoMapper.QueryableExtensions;
using Azure;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class FeedbackResponseService : IFeedbackResponseService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public FeedbackResponseService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Add(FeedbackResponse feedbackResponse)
        {
            _context.FeedbackResponses.Add(feedbackResponse);
        }

        public void Delete(int id)
        {
            _context.FeedbackResponses.Remove(_context.FeedbackResponses.Find(id)!);
        }

        public async Task<PagedList<FeedbackResponseDto>> GetChildrenFeedbackResponses(int parentResponseId, ChildrenFeedbackResponseParams childrenFeedbackResponseParams)
        {
            var feedbackResponses = LoadChildFeedback(parentResponseId);

            return await PagedList<FeedbackResponseDto>.CreateAsync(
                feedbackResponses.ProjectTo<FeedbackResponseDto>(_mapper.ConfigurationProvider),
                childrenFeedbackResponseParams.PageNumber,
                childrenFeedbackResponseParams.PageSize);
        }

        public IQueryable<FeedbackResponse> LoadChildFeedback(int parentResponseId)
        {
            var feedbackResponses = _context
                .FeedbackResponses.AsNoTracking()
                .Include(x => x.FeedbackResponses).ThenInclude(x => x.FeedbackResponses)
                .Where(x => x.ParentResponseId == parentResponseId);

            return feedbackResponses;
        }

        public async Task<FeedbackResponse> GetFeedbackResponse(int id)
        {
            return (await _context.FeedbackResponses.FindAsync(id))!;
        }

        public async Task<PagedList<FeedbackResponseDto>> GetFeedbackResponses(FeedbackResponseParams feedbackResponseParams)
        {
            var feedbackResponse = _context.FeedbackResponses.AsNoTracking().OrderByDescending(x=>x.CreateAt).AsQueryable();
            
            feedbackResponse = feedbackResponse.Where(x => x.ParentResponseId == null);

            if (feedbackResponseParams.FeedbackId != null)
            {
                feedbackResponse = feedbackResponse.Where(x => x.FeedbackId == feedbackResponseParams.FeedbackId);
            }

            return await PagedList<FeedbackResponseDto>.CreateAsync(
                feedbackResponse.ProjectTo<FeedbackResponseDto>(_mapper.ConfigurationProvider),
                feedbackResponseParams.PageNumber,
                feedbackResponseParams.PageSize);
        }

        public async Task<List<FeedbackResponse>> GetFeedbackResponses(int parentResponseId)
        {
            return await _context.FeedbackResponses.AsNoTracking()
                .Where(r => r.ParentResponseId == parentResponseId)
                .ToListAsync();
        }

        public async Task<List<FeedbackResponse>> GetFeedbackResponsesByFeedback(int feedbackId)
        {
            return await _context.FeedbackResponses
                .AsNoTracking()
                .Where(r => r.FeedbackId == feedbackId)
                .ToListAsync();
        }

        public void Update(FeedbackResponse feedbackResponse)
        {
            _context.FeedbackResponses.Update(feedbackResponse);
        }
    }
}
