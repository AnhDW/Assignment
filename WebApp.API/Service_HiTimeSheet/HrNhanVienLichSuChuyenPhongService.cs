using Microsoft.EntityFrameworkCore;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;

namespace WebApp.API.Service_HiTimeSheet
{
    public class HrNhanVienLichSuChuyenPhongService : IHrNhanVienLichSuChuyenPhongService
    {
        private readonly HiTimeSheetContext _context;
        private readonly IDbContextFactory<HiTimeSheetContext> _dbContextFactory;

        public HrNhanVienLichSuChuyenPhongService(HiTimeSheetContext context, IDbContextFactory<HiTimeSheetContext> dbContextFactory)
        {
            _context = context;
            _dbContextFactory = dbContextFactory;
        }

        public async Task<List<HrNhanVienLichSuChuyenPhong>> GetAll()
        {
            return await _context.HrNhanVienLichSuChuyenPhongs.ToListAsync();
        }

        public async Task<long> GetDepartmentIdByUserCodeAndDate(string userCode, DateTime date)
        {
            var result = await _context.HrNhanVienLichSuChuyenPhongs.Where(x => x.SoThe == userCode && x.TuNgay <= date && x.DenNgay >= date).FirstOrDefaultAsync();
            return result!.PhongBanId;
        }

        public async Task<long> GetDepartmentIdByUserCodeAndDateAsync(string userCode, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.HrNhanVienLichSuChuyenPhongs.Where(x => x.SoThe == userCode && x.TuNgay <= date && x.DenNgay >= date).FirstOrDefaultAsync();
            if(result == null)
            {
                return -100;
            }
            return result!.PhongBanId;
        }

        public async Task<List<string>> GetUserCodeByDepartmentAndDate(long departmentId, DateTime date)
        {
            var result = await _context.HrNhanVienLichSuChuyenPhongs.Where(x => x.PhongBanId == departmentId && x.TuNgay <= date.Date && x.DenNgay >= date.Date).ToListAsync();
            return result.Select(x => x.SoThe).ToList();
        }

        public async Task<List<string>> GetUserCodeByDepartmentAndDateAsync(long departmentId, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.HrNhanVienLichSuChuyenPhongs.Where(x=>x.PhongBanId==departmentId && x.TuNgay <= date.Date && x.DenNgay>= date.Date).ToListAsync();
            return result.Select(x => x.SoThe).ToList();
        }

        public async Task<List<string>> GetUserCodeByDepartmentIdsAndDateAsync(List<long> departmentIds, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.HrNhanVienLichSuChuyenPhongs.Where(x => x.TuNgay <= date.Date && x.DenNgay >= date.Date).ToListAsync();
            return result.Where(x => departmentIds.Contains(x.PhongBanId)).Select(x => x.SoThe).ToList();
        }

        public async Task<List<string>> GetUserCodeMonth(int month)
        {
            return await _context.HrNhanVienLichSuChuyenPhongs
                .Where(x => x.TuNgay.Month == month || x.DenNgay.Month == month).Select(x => x.SoThe).Distinct().ToListAsync();
        }
    }
}
