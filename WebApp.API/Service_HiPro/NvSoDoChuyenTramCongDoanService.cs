using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Service_HiPro
{
    public class NvSoDoChuyenTramCongDoanService : INvSoDoChuyenTramCongDoanService
    {
        private readonly IDbContextFactory<HiProContext> _dbContextFactory;
        private readonly HiProContext _hiProContext;
        private readonly IMapper _mapper;

        public NvSoDoChuyenTramCongDoanService(HiProContext hiProContext, IMapper mapper, IDbContextFactory<HiProContext> dbContextFactory)
        {
            _hiProContext = hiProContext;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public async Task<NvSoDoChuyenTramCongDoan> Get(string id)
        {
            return (await _hiProContext.NvSoDoChuyenTramCongDoans.FirstOrDefaultAsync(x => x.Oid.ToString() == id))!;
        }

        public async Task<NvSoDoChuyenTramCongDoan>  Get(string soDoChuyen, string tenTram, string maCongDoan)
        {
            var sdcT = await _hiProContext.NvSoDoChuyenTrams
                            .FirstOrDefaultAsync(x => x.TenTram == tenTram && x.SoDoChuyen.ToString() == soDoChuyen);
            var sdcTCd = await _hiProContext.NvSoDoChuyenTramCongDoans.Include(x => x.CongDoanChuanNavigation)
                .Where(x => x.Tram == sdcT!.Oid).ToListAsync();
            var result = sdcTCd.Where(x => x.CongDoanChuanNavigation!.MaCongDoan == maCongDoan).FirstOrDefault();
            return result!;
        }

        public async Task<PagedList<NvSoDoChuyenTramCongDoanDto>> GetAll(NvSoDoChuyenTramCongDoanParams nvSoDoChuyenTramCongDoanParams)
        {
            var query = _hiProContext.NvSoDoChuyenTramCongDoans.AsQueryable();

            if(nvSoDoChuyenTramCongDoanParams.SdcTram != null)
            {
                query = query.Where(x => x.Tram.ToString() == nvSoDoChuyenTramCongDoanParams.SdcTram);
            }

            return await PagedList<NvSoDoChuyenTramCongDoanDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<NvSoDoChuyenTramCongDoanDto>(_mapper.ConfigurationProvider),
                nvSoDoChuyenTramCongDoanParams.PageNumber,
                nvSoDoChuyenTramCongDoanParams.PageSize);
        }

        public async Task<List<NvSoDoChuyenTramCongDoan>> GetByIds(List<string> NvSoDoChuyenTramCongDoanIds)
        {
            var result = await _hiProContext.NvSoDoChuyenTramCongDoans.ToArrayAsync();
            return result.Where(x => NvSoDoChuyenTramCongDoanIds.Contains(x.Oid.ToString())).ToList();
        }

        public async Task<List<NvSoDoChuyenTramCongDoanDto>> GetByStationId(string stationId)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return _mapper.Map<List<NvSoDoChuyenTramCongDoanDto>>(
                await context.NvSoDoChuyenTramCongDoans
                    .Where(x => x.Tram.ToString() == stationId)
                    .ToListAsync());
        }

        public async Task<List<NvSoDoChuyenTramCongDoan>> GetByStationIds(List<string> stationIds)
        {
            var result = await _hiProContext.NvSoDoChuyenTramCongDoans.ToListAsync();
            return result.Where(x => stationIds.Contains(x.Tram.ToString())).ToList();
        }

        public async Task<List<string>> GetProcessCode(string soDoChuyen, string tenTram)
        {
            var sdcT = await _hiProContext.NvSoDoChuyenTrams
                .FirstOrDefaultAsync(x => x.TenTram == tenTram &&  x.SoDoChuyen.ToString() == soDoChuyen);
            var sdcTCd = await _hiProContext.NvSoDoChuyenTramCongDoans.Include(x=>x.CongDoanChuanNavigation)
                .Where(x => x.Tram == sdcT!.Oid).ToListAsync();
            var result = sdcTCd.Select(x=>x.CongDoanChuanNavigation!.MaCongDoan).ToList();
            return result!;
        }
    }
}
