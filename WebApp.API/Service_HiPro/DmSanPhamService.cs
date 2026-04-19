using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Service_HiPro
{
    public class DmSanPhamService : IDmSanPhamService
    {
        private readonly HiProContext _hiProContext;
        private readonly IMapper _mapper;

        public DmSanPhamService(HiProContext hiProContext, IMapper mapper)
        {
            _hiProContext = hiProContext;
            _mapper = mapper;
        }

        public async Task<DmSanPhamDto> Get(string id)
        {
            return _mapper.Map<DmSanPhamDto>(await _hiProContext.DmSanPhams.FindAsync(id));
        }

        public async Task<PagedList<DmSanPhamDto>> GetAll(DmSanPhamParams dmSanPhamParams)
        {
            var sanPhams = _hiProContext.DmSanPhams.AsQueryable();

            return await PagedList<DmSanPhamDto>.CreateAsync(
                sanPhams.AsNoTracking().ProjectTo<DmSanPhamDto>(_mapper.ConfigurationProvider),
                dmSanPhamParams.PageNumber,
                dmSanPhamParams.PageSize);
        }

        public async Task<long> GetDhIdByProductCode(string productCode)
        {
            var product = await _hiProContext.DmSanPhams.FirstOrDefaultAsync(x => x.MaSanPham == productCode);
            long dhId = product.Dhid ?? -1;
            return dhId;
        }
    }
}
