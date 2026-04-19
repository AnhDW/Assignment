using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Service_HiPro
{
    public class DmChuyenService : IDmChuyenService
    {
        private readonly IDbContextFactory<HiProContext> _dbContextFactory;
        private readonly HiProContext _hiProContext;
        private readonly IMapper _mapper;

        public DmChuyenService(HiProContext hiProContext, IMapper mapper, IDbContextFactory<HiProContext> dbContextFactory)
        {
            _hiProContext = hiProContext;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public async Task<DmChuyen> GetChuyen(string id)
        {
            return (await _hiProContext.DmChuyens.FindAsync(Guid.Parse(id)))!;
        }

        public async Task<DmChuyen> GetChuyenByCode(int lineCode)
        { 
            return (await _hiProContext.DmChuyens.FirstOrDefaultAsync(x => x.MaChuyen == lineCode))!;
        }

        public async Task<DmChuyen> GetChuyenByCodeAsync(int lineCode)
        {
            using var hiProContext = _dbContextFactory.CreateDbContext();
            return (await hiProContext.DmChuyens.FirstOrDefaultAsync(x => x.MaChuyen == lineCode))!;
        }

        public Task<List<DmChuyenDto>> GetChuyenByLaoDong(string soThe)
        {
            throw new NotImplementedException();
        }

        public async Task<PagedList<DmChuyenDto>> GetChuyens(DmChuyenParams dmChuyenParams)
        {
            var dmChuyens = _hiProContext
                .DmChuyens
                .OrderBy(x=>x.MaChuyen)
                .AsQueryable();

            return await PagedList<DmChuyenDto>.CreateAsync(
                dmChuyens.AsNoTracking().ProjectTo<DmChuyenDto>(_mapper.ConfigurationProvider),
                dmChuyenParams.PageNumber,
                dmChuyenParams.PageSize);
        }

        public async Task<List<DmChuyenDto>> GetChuyens()
        {
            return _mapper.Map<List<DmChuyenDto>>(await _hiProContext.DmChuyens.OrderBy(x => x.MaChuyen).ToListAsync());
        }
    }
}
