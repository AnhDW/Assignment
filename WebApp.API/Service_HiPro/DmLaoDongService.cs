using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Service_HiPro
{
    public class DmLaoDongService : IDmLaoDongService
    {
        private readonly HiProContext _hiProContext;
        private readonly IDbContextFactory<HiProContext> _dbContextFactory;
        private readonly IMapper _mapper;
        public DmLaoDongService(HiProContext hiProContext, IMapper mapper, IDbContextFactory<HiProContext> dbContextFactory)
        {
            _hiProContext = hiProContext;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void AddUser(DmLaoDong user)
        {
            _hiProContext.DmLaoDongs.Add(user);
        }

        public async Task<bool> CheckUserByCode(string code)
        {
            return await _hiProContext.DmLaoDongs.AnyAsync(x => x.SoThe == code);
        }

        public async Task<DmLaoDong> GetLaoDongByCode(string code)
        {
            return (await _hiProContext.DmLaoDongs.AsNoTracking().Include(x=>x.ChuyenNavigation).FirstOrDefaultAsync(x => x.SoThe == code))!;
        }

        public async Task<int> GetLineCodeByUserCode(string code)
        {
            var user = await _hiProContext.DmLaoDongs.AsNoTracking().Include(x => x.ChuyenNavigation).FirstOrDefaultAsync(x => x.SoThe == code);
            if (user == null)
            {
                return -100;
            }
            if (user.ChuyenNavigation == null)
            {
                return -100;
            }
            return user.ChuyenNavigation!.MaChuyen ?? -100;
        }

        public async Task<List<DmLaoDong>> GetUsers()
        {
            return await _hiProContext.DmLaoDongs.ToListAsync();
        }
        public async Task<List<DmLaoDong>> GetUsers(List<string> codes)
        {
            var result = await _hiProContext.DmLaoDongs.ToListAsync();
            return result.Where(x => codes.Contains(x.SoThe!)).ToList();
        }

        public async Task<bool> SaveAllChange()
        {
            return await _hiProContext.SaveChangesAsync() > 0;
        }

        public void UpdateUser(DmLaoDong user)
        {
            _hiProContext.DmLaoDongs.Update(user);
        }

        public void UpdateRange(List<DmLaoDong> users)
        {
            _hiProContext.DmLaoDongs.UpdateRange(users);
        }

        public async Task<bool> UpdateLineAsync(string code, Guid chuyen)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var user = await context.DmLaoDongs.FirstOrDefaultAsync(x => x.SoThe == code);
            if (user == null)
                return false;
            if (user.Chuyen != chuyen)
            {
                user.Chuyen = chuyen;
                context.Update(user);
                return await context.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<List<DmLaoDong>> GetUsersAsync(List<string> codes)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.DmLaoDongs.ToListAsync();
            return result.Where(x => codes.Contains(x.SoThe!)).ToList();
        }

        public async Task<List<DmLaoDong>> GetUsersAsync()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.DmLaoDongs.ToListAsync();
        }
    }
}
