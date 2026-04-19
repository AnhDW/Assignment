using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class LogService : ILogService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public LogService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Add(Log log)
        {
            _context.Logs.Add(log);
        }

        public void Delete(long id)
        {
            _context.Logs.Remove(_context.Logs.Find(id)!);
        }

        public async Task<LogDto> GetLog(long id)
        {
            return _mapper.Map<LogDto>(await _context.Logs.FindAsync(id));
        }

        public async Task<PagedList<LogDto>> GetLogs(LogParams logParams)
        {
            var logs = _context.Logs
                .AsNoTracking().OrderByDescending(x => x.CreatedAt).AsQueryable();
            if (logParams.UserId != null)
            {
                logs = logs.Where(x => x.UserId == logParams.UserId);
            }

            if (logParams.ActivityLog != null)
            {
                logs = logs.Where(x => x.ActivityLog.Contains(logParams.ActivityLog));
            }

            if(logParams.ActivityLogs.Count > 0)
            {
                foreach(var activityLog in logParams.ActivityLogs)
                {
                    logs = logs.Where(x => x.ActivityLog.Contains(activityLog));
                }
            }

            return await PagedList<LogDto>.CreateAsync(
                logs.ProjectTo<LogDto>(_mapper.ConfigurationProvider),
                logParams.PageNumber,
                logParams.PageSize);
        }

        public void Update(Log log)
        {
            _context.Logs.Update(log);
        }
    }
}
