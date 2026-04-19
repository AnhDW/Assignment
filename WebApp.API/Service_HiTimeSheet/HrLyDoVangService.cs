using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Dtos_HiTimeSheet;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Helpers;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;

namespace WebApp.API.Service_HiTimeSheet
{
    public class HrLyDoVangService : IHrLyDoVangService
    {
        private readonly HiTimeSheetContext _context;
        private readonly IMapper _mapper;

        public HrLyDoVangService(HiTimeSheetContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<HrLyDoVang> Get(int id)
        {
            return (await _context.HrLyDoVangs.FindAsync(id))!;
        }

        public async Task<List<HrLyDoVangDto>> GetAll()
        {
            return _mapper.Map<List<HrLyDoVangDto>>(await _context.HrLyDoVangs.ToListAsync());
        }

        public async Task<List<HiTimeSheetContext.LyDoVangTre>> GetLDVT(string maPb, DateTime date)
        {
            return await _context.VangTre(maPb, date);
        }

        public void Update(string userCode, DateTime date, string leaveCode, string note)
        {
            _context.CapNhatVangTre(userCode, date, leaveCode, note);
        }
    }
}
