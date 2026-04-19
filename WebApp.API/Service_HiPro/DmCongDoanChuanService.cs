using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Service_HiPro
{
    public class DmCongDoanChuanService : IDmCongDoanChuanService
    {
        private readonly HiProContext _hiProContext;
        private readonly IMapper _mapper;

        public DmCongDoanChuanService(HiProContext hiProContext, IMapper mapper)
        {
            _hiProContext = hiProContext;
            _mapper = mapper;
        }

        public async Task<DmCongDoanChuanDto> GetMaCDByCode(string maCongDoan)
        {
            return _mapper.Map<DmCongDoanChuanDto>(
                await _hiProContext.DmCongDoanChuans.FirstOrDefaultAsync(x=>x.MaCongDoan==maCongDoan));
        }

        public async Task<List<DmCongDoanChuanDto>> GetMaCDByCodes(List<string> maCongDoans)
        {
            var dmCongDoan = await _hiProContext.DmCongDoanChuans.ToListAsync();

            return _mapper.Map<List<DmCongDoanChuanDto>>(
                dmCongDoan.Where(x => maCongDoans.Contains(x.MaCongDoan!)).ToList());
        }

        public async Task<PagedList<DmCongDoanChuanDto>> GetCongDoanChuan(DmCongDoanChuanParams dmCongDoanChuanParams)
        {
            var query = _hiProContext.DmCongDoanChuans.AsQueryable();
            if (dmCongDoanChuanParams.ProcessCode != null)
            {
                query = query.Where(x => x.MaCongDoan!.Contains(dmCongDoanChuanParams.ProcessCode));
            }

            if(dmCongDoanChuanParams.ProcessName != null)
            {
                query = query.Where(x => x.TenCongDoan!.Contains(dmCongDoanChuanParams.ProcessName));
            }

            return await PagedList<DmCongDoanChuanDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<DmCongDoanChuanDto>(_mapper.ConfigurationProvider),
                dmCongDoanChuanParams.PageNumber,
                dmCongDoanChuanParams.PageSize);
        }

        public async Task<string> GetTenCongDoanByCode(string maCongDoan)
        {
            var congDoan = await _hiProContext.DmCongDoanChuans.FirstOrDefaultAsync(x => x.MaCongDoan == maCongDoan);
            return (congDoan == null ? null : congDoan.TenCongDoan)!;
        }

        public async Task<List<DmCongDoanChuanDto>> GetMaCDByCodes(string maCongDoan)
        {
            return _mapper.Map<List<DmCongDoanChuanDto>>(
                await _hiProContext.DmCongDoanChuans.Where(x => x.MaCongDoan == maCongDoan).ToListAsync());
        }

        public async Task<List<DmCongDoanChuan>> GetByIds(List<string> ids)
        {
            var result = await _hiProContext.DmCongDoanChuans.ToListAsync();
            return result.Where(x => ids.Contains(x.Oid.ToString())).ToList();
        }
    }
}
