using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Service_HiPro
{
    public class NvSoDoChuyenTramService : INvSoDoChuyenTramService
    {
        private readonly IDbContextFactory<HiProContext> _dbContextFactory;
        private readonly HiProContext _hiProContext;
        private readonly IMapper _mapper;

        public NvSoDoChuyenTramService(HiProContext hiProContext, IMapper mapper, IDbContextFactory<HiProContext> dbContextFactory)
        {
            _hiProContext = hiProContext;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public async Task<NvSoDoChuyenTramDto> Get(string id)
        {
            return _mapper.Map<NvSoDoChuyenTramDto>(await _hiProContext.NvSoDoChuyenTrams.FindAsync(Guid.Parse(id)));
        }

        public async Task<NvSoDoChuyenTramDto> Get(string sdc, string tenTram)
        {
            return _mapper.Map<NvSoDoChuyenTramDto>(await _hiProContext.NvSoDoChuyenTrams.FirstOrDefaultAsync(x => x.SoDoChuyen.ToString() == sdc && x.TenTram == tenTram));
        }

        public async Task<PagedList<NvSoDoChuyenTramDto>> GetAll(NvSoDoChuyenTramParams nvSoDoChuyenTramParams)
        {
            var nvSoDoChuyenTrams = _hiProContext.NvSoDoChuyenTrams.AsQueryable();

            if (nvSoDoChuyenTramParams.SoDoChuyen != null)
            {
                nvSoDoChuyenTrams = nvSoDoChuyenTrams
                    .Where(x => x.SoDoChuyen == Guid.Parse(nvSoDoChuyenTramParams.SoDoChuyen))
                    .OrderBy(x => x.TenTram);
            }

            return await PagedList<NvSoDoChuyenTramDto>.CreateAsync(
                nvSoDoChuyenTrams.AsNoTracking().ProjectTo<NvSoDoChuyenTramDto>(_mapper.ConfigurationProvider),
                nvSoDoChuyenTramParams.PageNumber,
                nvSoDoChuyenTramParams.PageSize);
        }

        public async Task<List<NvSoDoChuyenTramDto>> GetAll(string SoDoChuyenId)
        {
            return await _hiProContext
                .NvSoDoChuyenTrams
                .AsNoTracking()
                .Where(x => x.SoDoChuyen == Guid.Parse(SoDoChuyenId))
                .ProjectTo<NvSoDoChuyenTramDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<List<NvSoDoChuyenTramDto>> GetByLineDiagramId(string lineDiagramId)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return _mapper.Map<List<NvSoDoChuyenTramDto>>(await context.NvSoDoChuyenTrams
                .Where(x => x.SoDoChuyen.ToString() == lineDiagramId)
                .ToListAsync());
        }
    }
}
