using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Service_HiPro
{
    public class NvQuiTrinhCongNgheService : INvQuiTrinhCongNgheService
    {
        private readonly HiProContext _hiProContext;
        private readonly IMapper _mapper;

        public NvQuiTrinhCongNgheService(HiProContext hiProContext, IMapper mapper)
        {
            _hiProContext = hiProContext;
            _mapper = mapper;
        }
        public async Task<NvQuiTrinhCongNghe> GetById(string quiTrinhCongNgheId)
        {
            return (await _hiProContext.NvQuiTrinhCongNghes.FirstOrDefaultAsync(x=>x.Oid.ToString() == quiTrinhCongNgheId))!;
        }
    }
}
