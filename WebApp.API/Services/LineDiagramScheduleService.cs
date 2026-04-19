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
    public class LineDiagramScheduleService : ILineDiagramScheduleService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public LineDiagramScheduleService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Add(LineDiagramSchedule lineDiagramSchedule)
        {
            _context.LineDiagramSchedules.Add(lineDiagramSchedule);
        }

        public async Task<bool> CheckLineDiagramSchedule(int lineCode, string productCode, DateTime date)
        {
            return await _context.LineDiagramSchedules.AnyAsync(x => x.LineCode == lineCode && x.ProductCode == productCode && x.Date == date);
        }

        public async Task<List<LineDiagramSchedule>> GetLineDiagramSchedule(int lineCode, DateTime time)
        {
            return (await _context.LineDiagramSchedules
                .Where(
                x => x.LineCode == lineCode
                && x.Date.Date == time.Date
                && x.StartTime <= time
                && x.EndTime >= time).ToListAsync())!;
        }

        public void Delete(LineDiagramSchedule lineDiagramSchedule)
        {
            _context.LineDiagramSchedules.Remove(lineDiagramSchedule);
        }

        public async Task<LineDiagramSchedule> GetLineDiagramSchedule(long id)
        {
            return (await _context.LineDiagramSchedules.FindAsync(id))!;
        }

        public async Task<PagedList<LineDiagramScheduleDto>> GetLineDiagramSchedules(LineDiagramScheduleParams lineDiagramScheduleParams)
        {
            var ldSchedules = _context.LineDiagramSchedules.AsQueryable();

            if(lineDiagramScheduleParams.LineCode != null)
            {
                ldSchedules = ldSchedules.Where(x => x.LineCode == lineDiagramScheduleParams.LineCode);
            }

            if (lineDiagramScheduleParams.Date != null)
            {
                ldSchedules = ldSchedules.Where(x => x.Date.Date == lineDiagramScheduleParams.Date.Value.Date);
            }

            return await PagedList<LineDiagramScheduleDto>.CreateAsync(
                ldSchedules.AsNoTracking().ProjectTo<LineDiagramScheduleDto>(_mapper.ConfigurationProvider),
                lineDiagramScheduleParams.PageNumber,
                lineDiagramScheduleParams.PageSize);
        }

        public void Update(LineDiagramSchedule lineDiagramSchedule)
        {
            _context.LineDiagramSchedules.Update(lineDiagramSchedule);
        }
    }
}
