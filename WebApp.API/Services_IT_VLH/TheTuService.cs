using Microsoft.EntityFrameworkCore;
using WebApp.API.Entities_IT_VLH;
using WebApp.API.Services_IT_VLH.IServices_IT_VLH;

namespace WebApp.API.Services_IT_VLH
{
    public class TheTuService : ITheTuService
    {
        private readonly IT_VLHContext _context;

        public TheTuService(IT_VLHContext context)
        {
            _context = context;
        }

        public async Task<string> GetMaNVByMaTheTu(string maTheTu)
        {
            var theTu = await _context.TheTus.FirstOrDefaultAsync(x => x.MaTheTu == maTheTu);
            return theTu == null ? "" : theTu.MaNv;
        }
    }
}
