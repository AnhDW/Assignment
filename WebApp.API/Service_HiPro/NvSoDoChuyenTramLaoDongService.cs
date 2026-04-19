using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Service_HiPro
{
    public class NvSoDoChuyenTramLaoDongService : INvSoDoChuyenTramLaoDongService
    {
        private readonly IDbContextFactory<HiProContext> _dbContextFactory;
        private readonly HiProContext _hiProContext;
        private readonly IMapper _mapper;

        public NvSoDoChuyenTramLaoDongService(HiProContext hiProContext, IMapper mapper, IDbContextFactory<HiProContext> dbContextFactory)
        {
            _hiProContext = hiProContext;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public async Task<List<NvSoDoChuyenTramLaoDongDto>> GetAll(string soThe)
        {
            return await _hiProContext
                .NvSoDoChuyenTramLaoDongs
                .AsNoTracking()
                .Where(x=>x.LaoDongNavigation.SoThe == soThe)
                .ProjectTo<NvSoDoChuyenTramLaoDongDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<List<NvSoDoChuyenTramLaoDongDto>> GetAll()
        {
            return await _hiProContext
                .NvSoDoChuyenTramLaoDongs
                .AsNoTracking()
                .ProjectTo<NvSoDoChuyenTramLaoDongDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<List<NvSoDoChuyenTramLaoDongDto>> GetByStationId(string stationId)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return _mapper.Map<List<NvSoDoChuyenTramLaoDongDto>>(await context
                .NvSoDoChuyenTramLaoDongs
                .Where(x => x.Tram == Guid.Parse(stationId))
                .ToListAsync());
        }

        public async Task<List<string>> GetUserByChuyen(int maChuyen)
        {
            var codes = await _hiProContext
                .NvSoDoChuyenTramLaoDongs
                .AsNoTracking()
                .Where(x => x.TramNavigation!.SoDoChuyenNavigation!.ChuyenNavigation!.MaChuyen == maChuyen)
                .Select(x => x.LaoDongNavigation!.SoThe)
                .Distinct()
                .ToListAsync();
            return codes;
        }

        public async Task<List<string>> GetUserByChuyen(List<int?> maChuyens)
        {
            var codes = await _hiProContext
                .NvSoDoChuyenTramLaoDongs
                .Include(x=>x.TramNavigation)
                .ThenInclude(x=>x.SoDoChuyenNavigation)
                .ThenInclude(x=>x.ChuyenNavigation)
                .Include(x=>x.LaoDongNavigation)
                .ToListAsync();
                //.AsNoTracking()
                codes = codes
                .Where(x => maChuyens.Contains(x.TramNavigation!.SoDoChuyenNavigation!.ChuyenNavigation!.MaChuyen))
                .Distinct()
                .ToList();
            return codes.Select(x => x.LaoDongNavigation!.SoThe).ToList()!;
        }
    }
}
