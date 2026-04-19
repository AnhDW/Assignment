using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Entities_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Service_HiPro
{
    public class NvQuiTrinhCongNgheChiTietService : INvQuiTrinhCongNgheChiTietService
    {
        private readonly HiProContext _hiProContext;
        private readonly IMapper _mapper;

        public NvQuiTrinhCongNgheChiTietService(HiProContext hiProContext, IMapper mapper)
        {
            _hiProContext = hiProContext;
            _mapper = mapper;
        }

        public async Task<List<NvQuiTrinhCongNgheChiTiet>> GetByQTCN(string qtcnId)
        {
            return await _hiProContext.NvQuiTrinhCongNgheChiTiets.Where(x => x.QuiTrinh.ToString() == qtcnId).ToListAsync();
        }

        public string GetDescription(NvQuiTrinhCongNgheChiTiet quiTrinhChiTiet)
        {
            var viTri = quiTrinhChiTiet.ViTriNavigation ?? new DmViTri();
            var quyCach = quiTrinhChiTiet.QuyCachNavigation ?? new DmQuyCach();
            var chiTiet = quiTrinhChiTiet.ChiTietNavigation ?? new DmChiTiet();
            var dinhMuc = quiTrinhChiTiet?.DinhMucNavigation ?? new DmDinhMuc();
            var moTa = $"{viTri.MoTa}, {quyCach.MoTa} ({chiTiet.MoTa})*{dinhMuc.ThuTu}";
            return moTa;
        }

        public async Task<NvQuiTrinhCongNgheChiTiet> GetQuiTrinh(string id)
        {
            return (await _hiProContext.NvQuiTrinhCongNgheChiTiets.AsNoTracking()
                .Include(x => x.ViTriNavigation)
                .Include(x => x.QuyCachNavigation)
                .Include(x => x.ChiTietNavigation)
                .Include(x => x.DinhMucNavigation)
                .FirstOrDefaultAsync(x => x.Oid.ToString() == id))!;
        }

        public async Task<int> GetSTTQuiTrinh(string quiTrinh, string congDoanChuan)
        {
            var quiTrinhChiTiet = await _hiProContext.NvQuiTrinhCongNgheChiTiets.FirstOrDefaultAsync(x=>x.QuiTrinh.ToString()==quiTrinh && x.CongDoanChuan.ToString()==congDoanChuan);
            if (quiTrinhChiTiet == null)
            {
                return -100;
            }
            return quiTrinhChiTiet!.Stt ?? -100;
        }

        public async Task<int> GetSTTQuiTrinh(string id)
        {
            var quiTrinhChiTiet = await _hiProContext.NvQuiTrinhCongNgheChiTiets.FirstOrDefaultAsync(x => x.Oid.ToString() == id);
            if(quiTrinhChiTiet == null)
            {
                return -100;
            }
            return quiTrinhChiTiet.Stt ?? -100;
        }
    }
}
