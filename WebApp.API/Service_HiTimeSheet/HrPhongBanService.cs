using Microsoft.EntityFrameworkCore;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;

namespace WebApp.API.Service_HiTimeSheet
{
    public class HrPhongBanService : IHrPhongBanService
    {
        private readonly HiTimeSheetContext _context;
        private readonly IDbContextFactory<HiTimeSheetContext> _dbContextFactory;
        public HrPhongBanService(HiTimeSheetContext context, IDbContextFactory<HiTimeSheetContext> dbContextFactory)
        {
            _context = context;
            _dbContextFactory = dbContextFactory;
        }

        public async Task<HrPhongBan> GetHrPhongBanById(long id)
        {
            return (await _context.HrPhongBans.FindAsync(id))!;
        }

        public async Task<HrPhongBan> GetHrPhongBanByIdAsync(long id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.HrPhongBans.FindAsync(id))!;
        }

        public async Task<HrPhongBan> GetHrPhongBanByLineCode(int lineCode)
        {
            return (await _context.HrPhongBans.FirstOrDefaultAsync(x => x.MaChuyen == lineCode.ToString()))!;
        }
        public async Task<HrPhongBan> GetHrPhongBanByLineCodeAsync(int lineCode)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.HrPhongBans.FirstOrDefaultAsync(x => x.MaChuyen == lineCode.ToString()))!;
        }
        public async Task<long> GetHrPhongBanIdByLineCodeAsync(int lineCode)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.HrPhongBans.FirstOrDefaultAsync(x => x.MaChuyen == lineCode.ToString());
            return result == null ? -100 : result.Id;
        }

        public async Task<List<HrPhongBan>> GetHrPhongBans()
        {
            return await _context.HrPhongBans.ToListAsync();
        }
    }
}
