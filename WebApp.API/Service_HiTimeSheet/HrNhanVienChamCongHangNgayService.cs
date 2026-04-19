using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Helpers;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApp.API.Service_HiTimeSheet
{
    public class HrNhanVienChamCongHangNgayService : IHrNhanVienChamCongHangNgayService
    {
        private readonly IDbContextFactory<HiTimeSheetContext> _dbContextFactory;
        private readonly HiTimeSheetContext _context;

        public HrNhanVienChamCongHangNgayService(IDbContextFactory<HiTimeSheetContext> dbContextFactory, HiTimeSheetContext context)
        {
            _dbContextFactory = dbContextFactory;
            _context = context;
        }

        public async Task<List<HrNhanVienChamCongHangNgay>> GetAllAsync(DateOnly date, int pageNumber, int pageSize)
        {
            using var context = _dbContextFactory.CreateDbContext();
            context.ChangeTableName(SetTableNameHrNhanVienChamCongNgay(date));
            return await context.HrNhanVienChamCongHangNgays.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<PagedList<HrNhanVienChamCongHangNgay>> GetAllAsync(HrNhanVienChamCongHangNgayParams leaveParams)
        {
            using var context = _dbContextFactory.CreateDbContext();
            context.ChangeTableName(SetTableNameHrNhanVienChamCongNgay(leaveParams.Date));
            var tableName = SetTableNameHrNhanVienChamCongNgay(leaveParams.Date);
            var result = context.HrNhanVienChamCongHangNgays.FromSqlRaw($"SELECT * FROM {tableName}");
            if (leaveParams.UserCode != null)
            {
                result = result.Where(x => x.SoThe == leaveParams.UserCode);
            }
            return await PagedList<HrNhanVienChamCongHangNgay>.CreateAsync(
                result.AsNoTracking(),
                leaveParams.PageNumber,
                leaveParams.PageSize);

        }

        public async Task<HrNhanVienChamCongHangNgay> GetAsync(string userCode, DateOnly date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var tableName = SetTableNameHrNhanVienChamCongNgay(date);

            var tableExists = await TableExistsAsync(context, tableName); 
            if (!tableExists) return null;

            var query = context.Set<HrNhanVienChamCongHangNgay>().FromSqlRaw($"SELECT * FROM {tableName}");
            return (await query.AsNoTracking().FirstOrDefaultAsync(x => x.SoThe == userCode && x.NgayThang == date))!;
        }

        private async Task<bool> TableExistsAsync(DbContext context, string tableName)
        {
            await context.Database.OpenConnectionAsync();
            using var command = context.Database.GetDbConnection().CreateCommand();
            command.CommandText = $@"
            SELECT CASE WHEN EXISTS (
                SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '{tableName}'
            ) THEN 1 ELSE 0 END";

            var result = (int)await command.ExecuteScalarAsync();
            return result == 1;
        }

        public async Task<List<HrNhanVienChamCongHangNgay>> GetLdvAsync(DateOnly date, long phongBanId)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var tableName = SetTableNameHrNhanVienChamCongNgay(date);
            var query = context.Set<HrNhanVienChamCongHangNgay>().FromSqlRaw($"SELECT * FROM {tableName}");
            return await query.AsNoTracking().Where(x => x.NgayThang == date && x.PhongBanId == phongBanId && x.LeaveCode != null).ToListAsync();
        }

        public async Task<List<HrNhanVienChamCongHangNgay>> GetLdvAsync(List<string> userCodes, DateOnly date)
        {
            if (userCodes == null || !userCodes.Any())
                return new List<HrNhanVienChamCongHangNgay>();
            using var context = _dbContextFactory.CreateDbContext();
            var tableName = SetTableNameHrNhanVienChamCongNgay(date);
            var parameters = string.Join(", ", userCodes.Select(code => $"'{code.Replace("'", "''")}'"));
            var query = context.Set<HrNhanVienChamCongHangNgay>()
                .FromSqlRaw($"SELECT * FROM {tableName} WHERE SoThe IN ({parameters}) AND NgayThang = '{date}' AND LeaveCode IS NOT NULL AND GioVao IS NULL");
            var result = query.ToList();
            return await query.ToListAsync();
        }

        private string SetTableNameHrNhanVienChamCongNgay(DateOnly date)
        {
            return $"Hr_NhanVien_ChamCongHangNgay_{date.Month}{date.Year}";
        }
    }
}
