using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Service_HiPro
{
    public class NvSoDoChuyenService : INvSoDoChuyenService
    {
        private readonly IDbContextFactory<HiProContext> _dbContextFactory;
        private readonly HiProContext _hiProContext;
        private readonly IMapper _mapper;

        public NvSoDoChuyenService(HiProContext hiProContext, IMapper mapper, IDbContextFactory<HiProContext> dbContextFactory)
        {
            _hiProContext = hiProContext;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public async Task<NvSoDoChuyenDto> Get(string id)
        {
            return (await _hiProContext.NvSoDoChuyens
                .AsNoTracking()
                .ProjectTo<NvSoDoChuyenDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Oid.ToString() == id))!;
        }

        public async Task<PagedList<NvSoDoChuyenDto>> GetAll(NvSoDoChuyenParams nvSoDoChuyenParams)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var nvSoDoChuyens = context.NvSoDoChuyens.AsQueryable();

            if(nvSoDoChuyenParams.MaSanPham != null)
            {
                nvSoDoChuyens = nvSoDoChuyens.Where(x => x.QuiTrinhNavigation!.SanPhamNavigation!.MaSanPham == nvSoDoChuyenParams.MaSanPham);
            }

            if (nvSoDoChuyenParams.Chuyen != null)
            {
                nvSoDoChuyens = nvSoDoChuyens.Where(x => x.Chuyen == Guid.Parse(nvSoDoChuyenParams.Chuyen!));
            }

            if (nvSoDoChuyenParams.MaChuyen != null)
            {
                nvSoDoChuyens = nvSoDoChuyens.Where(x => x.ChuyenNavigation!.MaChuyen == nvSoDoChuyenParams.MaChuyen);
            }

            return await PagedList<NvSoDoChuyenDto>.CreateAsync(
                nvSoDoChuyens.AsNoTracking().ProjectTo<NvSoDoChuyenDto>(_mapper.ConfigurationProvider),
                nvSoDoChuyenParams!.PageNumber,
                nvSoDoChuyenParams.PageSize
                );
        }

        public async Task<List<NvSoDoChuyenDto>> GetAll()
        {
            return await _hiProContext
                .NvSoDoChuyens
                .AsNoTracking()
                .ProjectTo<NvSoDoChuyenDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<List<NvSoDoChuyenDto>> GetAll(List<string> soPhieus)
        {
            var result = await _hiProContext.NvSoDoChuyens.Include(x=>x.QuiTrinhNavigation).ThenInclude(x=>x.SanPhamNavigation).ToListAsync();
            return _mapper.Map<List<NvSoDoChuyenDto>>(result.Where(x=>soPhieus.Contains(x.SoPhieu)).ToList());
        }

        public async Task<NvSoDoChuyenDto> GetAsync(string id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.NvSoDoChuyens.AsNoTracking()
                .ProjectTo<NvSoDoChuyenDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Oid.ToString() == id))!;
        }

        public async Task<List<NvSoDoChuyenDto>> GetByChuyen(string chuyen)
        {
            return await _hiProContext
                .NvSoDoChuyens
                .AsNoTracking()
                .Where(x=>x.Chuyen == Guid.Parse(chuyen))
                .ProjectTo<NvSoDoChuyenDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<NvSoDoChuyenDto> GetLineDiagram(string id)
        {
            return _mapper.Map<NvSoDoChuyenDto>(await _hiProContext.NvSoDoChuyens.FirstOrDefaultAsync(x => x.Oid.ToString() == id));
        }

        public async Task<List<string>> GetSoPhieu()
        {
            return (await _hiProContext .NvSoDoChuyens.AsNoTracking().Select(x=>x.SoPhieu).ToListAsync())!;
        }
    }
}
