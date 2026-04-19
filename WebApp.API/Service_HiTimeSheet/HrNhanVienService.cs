using Microsoft.EntityFrameworkCore;
using WebApp.API.Entities_HiPro;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;

namespace WebApp.API.Service_HiTimeSheet
{
    public class HrNhanVienService : IHrNhanVienService
    {
        private readonly HiTimeSheetContext _context;
        private readonly IDbContextFactory<HiTimeSheetContext> _dbContextFactory;

        public HrNhanVienService(HiTimeSheetContext context, IDbContextFactory<HiTimeSheetContext> dbContextFactory)
        {
            _context = context;
            _dbContextFactory = dbContextFactory;
        }

        public async Task<long> GetPhongBanByUserCode(string code)
        {
            var user = await _context.HrNhanViens.FirstOrDefaultAsync(x => x.SoThe == code);
            if (user==null)
            {
                return -100;
            }
            return user!.PhongBanId ?? -100;
        }

        public async Task<long> GetPhongBanByUserCodeAsync(string code)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var user = await context.HrNhanViens.FirstOrDefaultAsync(x => x.SoThe == code);
            if (user == null)
            {
                return -100;
            }
            return user!.PhongBanId ?? -100;
        }

        public async Task<List<HrNhanVien>> GetUsers()
        {
            return await _context.HrNhanViens.ToListAsync();      
        }

        public async Task<List<HrNhanVien>> GetUsersAsync()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.HrNhanViens.ToListAsync();
        }

        public async Task<List<string>> GetUserCodesByPhongBanIdAsync(long departmentId)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.HrNhanViens.Where(x => x.PhongBanId == departmentId).Select(x => x.SoThe).ToListAsync())!;
        }

        public async Task<List<HrNhanVien>> GetUsersByPhongBanIdNotLeader(long departmentId)
        {
            return await _context.HrNhanViens.Where(x => x.PhongBanId == departmentId && x.ToTruong != true).ToListAsync();
        }

        public void Add(HrNhanVien hrNhanVien)
        {
            _context.HrNhanViens.Add(hrNhanVien);
        }

        public void Update(HrNhanVien hrNhanVien)
        {
            _context.HrNhanViens.Update(hrNhanVien);
        }

        public void Delete(HrNhanVien hrNhanVien)
        {
            _context.HrNhanViens.Remove(hrNhanVien);
        }

        public async Task<bool> SaveAllChange()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<HrNhanVien>> GetByUserCodes(List<string> userCodes)
        {
            var user = await _context.HrNhanViens.ToListAsync();
            return user.Where(x=>userCodes.Contains(x.SoThe!)).ToList();
        }

        public async Task<bool> SetLeader(List<string> userCodes)
        {
            var userCodeList = string.Join(",", userCodes.Select(c => $"'{c}'")); // Chuyển về chuỗi SQL
            var query = $"UPDATE Hr_NhanVien SET ToTruong = 1 WHERE SoThe IN ({userCodeList})";

            return await _context.Database.ExecuteSqlRawAsync(query) > 0;
        }

        public async Task<bool> CheckLeaderAsync(string userCode)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.HrNhanViens.FirstOrDefaultAsync(x => x.SoThe == userCode);
            if(result == null)
            {
                return false;
            }
            return result.ToTruong ?? false;
        }

        public async Task<HrNhanVien> GetByUserCode(string userCode)
        {
            return (await _context.HrNhanViens.FirstOrDefaultAsync(x => x.SoThe == userCode))!;
        }
    }
}
