using Microsoft.EntityFrameworkCore;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;

namespace WebApp.API.Service_HiTimeSheet
{
    public class HrNhanVienLichSuChuyenPhongViTriService : IHrNhanVienLichSuChuyenPhongViTriService
    {
        private readonly HiTimeSheetContext _context;
        private readonly IDbContextFactory<HiTimeSheetContext> _dbContextFactory;

        public HrNhanVienLichSuChuyenPhongViTriService(HiTimeSheetContext context, IDbContextFactory<HiTimeSheetContext> dbContextFactory)
        {
            _context = context;
            _dbContextFactory = dbContextFactory;
        }


        public async Task<bool> CheckLeader(string userCode, DateTime date)
        {
            var result = await _context.HrNhanVienLichSuChuyenPhongViTris
                .FirstOrDefaultAsync(x => x.SoThe == userCode && x.TuNgay <= date && x.DenNgay >= date);
            if (result == null) return false;
            return result.ToTruong ?? false;
        }

        public async Task<bool> CheckLeaderAsync(string userCode, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.HrNhanVienLichSuChuyenPhongViTris
                .FirstOrDefaultAsync(x => x.SoThe == userCode && x.TuNgay <= date && x.DenNgay >= date);
            if (result == null) return false;
            return result.ToTruong ?? false;
        }
    }
}
