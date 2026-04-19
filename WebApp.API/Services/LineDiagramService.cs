using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Entities_HiPro;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace WebApp.API.Services
{
    public class LineDiagramService : ILineDiagramService
    {
        private readonly AppDbContext _context;
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly IMapper _mapper;

        public LineDiagramService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(LineDiagram lineDiagram)
        {
            _context.LineDiagrams.Add(lineDiagram);
        }

        public void Delete(int id)
        {
            _context.LineDiagrams.Remove(_context.LineDiagrams.Find(id)!);
        }

        public async Task<LineDiagramDto> GetLineDiagram(int id)
        {
            return _mapper.Map<LineDiagramDto>(await _context.LineDiagrams.FindAsync(id));
        }

        public async Task<bool> CheckLineDiagramBySDC(string sdcId)
        {
            return !(await _context.LineDiagrams.AnyAsync(x => x.SoDoChuyenId == sdcId));
        }

        public async Task<PagedList<LineDiagramDto>> GetLineDiagrams(List<int?> lineCodes, LineDiagramParams lineDiagramParams)
        {
            //var lineDiagrams = _context.LineDiagrams
            //    .AsNoTracking()
            //    .OrderBy(x => x.MaChuyen)
            //    .AsQueryable();

            var lineDiagrams = await _context.LineDiagrams
                .OrderBy(x => x.MaChuyen)
                .ToListAsync();

            lineDiagrams = lineDiagrams.Where(x => lineCodes.Contains(x.MaChuyen)).ToList();

            if (lineDiagramParams.ChuyenId != null)
            {
                lineDiagrams = lineDiagrams.Where(x => x.ChuyenId == lineDiagramParams.ChuyenId).ToList();
            }

            if (lineDiagramParams.TenChuyen != null)
            {
                lineDiagrams = lineDiagrams.Where(x => x.TenChuyen.Contains(lineDiagramParams.TenChuyen)).ToList();
            }

            if (lineDiagramParams.SoPhieu != null)
            {
                lineDiagrams = lineDiagrams.Where(x => x.SoPhieu.Contains(lineDiagramParams.SoPhieu)).ToList();
            }

            return await PagedList<LineDiagramDto>.CreateAsync(
                lineDiagrams.AsQueryable().AsNoTracking().ProjectTo<LineDiagramDto>(_mapper.ConfigurationProvider),
                lineDiagramParams.PageNumber,
                lineDiagramParams.PageSize);
        }

        public void Update(LineDiagram lineDiagram)
        {
            _context.Update(lineDiagram);
        }

        public async Task<LineDiagram> GetLineDiagramById(int id)
        {
            return (await _context.LineDiagrams.FindAsync(id))!;
        }

        public async Task<List<LineDiagram>> GetLineDiagramByChuyen(string chuyenId)
        {
            return await _context.LineDiagrams.Where(x=>x.ChuyenId==chuyenId).ToListAsync();
        }

        public async Task<bool> CheckIsActiveBySDC(string sdcId)
        {
            var lineDiagram = await _context.LineDiagrams.FirstOrDefaultAsync(x => x.SoDoChuyenId == sdcId);
            if(lineDiagram == null)
            {
                return false;
            }
            return lineDiagram!.IsActive;
        }

        public async Task<List<LineDiagram>> GetListLineDiagram()
        {
            return await _context.LineDiagrams.ToListAsync();
        }

        public async Task<List<LineDiagram>> GetDiagramIsActiveByLine(List<int?> lineCodes)
        {
            var query = await _context.LineDiagrams.ToArrayAsync();
            return query.Where(x => lineCodes.Contains(x.MaChuyen) && x.IsActive).ToList();
        }

        public async Task<bool> CheckIsActiveBySDCAsync(string sdcId)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var lineDiagram = await context.LineDiagrams.FirstOrDefaultAsync(x => x.SoDoChuyenId == sdcId);
            if (lineDiagram == null)
            {
                return false;
            }
            return lineDiagram!.IsActive;
        }

        public void Delete(LineDiagram lineDiagram)
        {
            _context.LineDiagrams.Remove(lineDiagram);
        }
    }
}
