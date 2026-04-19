using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Entities_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Service_HiPro
{
    public class BaoCaoNangSuatNgayService : IBaoCaoNangSuatNgayService
    {
        private readonly HiProContext _hiProContext;
        private readonly IMapper _mapper;

        public BaoCaoNangSuatNgayService(HiProContext hiProContext, IMapper mapper)
        {
            _hiProContext = hiProContext;
            _mapper = mapper;
        }

        public async Task<int> GetProductivity(int? line, DateTime dateTime)
        {
            var data = await _hiProContext.BaoCaoNangSuatNgays
                .FirstOrDefaultAsync(x=>x.Ngay!.Value.Date == dateTime && x.Line == "Nhập kho ngày");
            var property = typeof(BaoCaoNangSuatNgay).GetProperty("Line" + line);
            if (property == null)
            {
                throw new Exception($"Property '{line}' not found.");
            }

            var value = property.GetValue(data)?.ToString();
            if (value == null)
            {
                throw new Exception($"Value for property 'Line{line}' is null.");
            }

            return int.Parse(value);
        }

        public async Task<int> GetTarget(int? line, DateTime dateTime)
        {
            var data = await _hiProContext.BaoCaoNangSuatNgays
                .FirstOrDefaultAsync(x=>x.Ngay!.Value.Date == dateTime.Date && x.Line == "Mục tiêu ngày");
            var property = typeof(BaoCaoNangSuatNgay).GetProperty("Line" + line);
            if (property == null)
            {
                throw new Exception($"Property '{line}' not found.");
            }

            var value = property.GetValue(data)?.ToString();
            if (value == null)
            {
                throw new Exception($"Value for property 'Line{line}' is null.");
            }

            return int.Parse(value);
        }
    }
}
