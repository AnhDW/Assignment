using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly IMapper _mapper;
        public UserService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public async Task<ApplicationUser> GetUserById(string id)
        {
            return (await _context.ApplicationUsers.FindAsync(id))!;
        }

        public async Task<List<UserDto>> GetUsers()
        {
            return _mapper.Map<List<UserDto>>(await _context.ApplicationUsers.ToListAsync());
        }

        public async Task<PagedList<UserDto>> GetUsers(UserParams userParams)
        {
            var users = _context.ApplicationUsers
                .AsNoTracking()
                .OrderBy(x=>x.Code)
                .AsQueryable();

            if (userParams.MaChuyen != null && userParams.MaChuyen != 0)
            {
                users = users.Where(x => x.LineCode == userParams.MaChuyen);
            }

            if (!string.IsNullOrEmpty(userParams.SoThe))
            {
                users = users.Where(x => x.Code!.Contains(userParams.SoThe));
            }

            if(!string.IsNullOrEmpty(userParams.Username))
            {
                users = users.Where(x => x.FullName!.Contains(userParams.Username));
            }

            if (userParams.IsAssigned == true)
            {
                users = users.Where(x => x.Assignments1.Any(x => x.Date.Date == userParams.Date));
            }

            if (userParams.IsAssigned == false)
            {
                users = users.Where(x => !x.Assignments1.Any(x => x.Date.Date == userParams.Date));
            }

            return await PagedList<UserDto>.CreateAsync(
                users.ProjectTo<UserDto>(_mapper.ConfigurationProvider),
                userParams.PageNumber,
                userParams.PageSize
            );
        }

        public async Task<List<UserDto>> GetUsersByCodes(List<string> codes)
        {
            var users = await _context.ApplicationUsers.ToListAsync();
            users = users.Where(x => codes.Contains(x.Code!)).ToList();
            return _mapper.Map<List<UserDto>>(users);
        }

        public async Task<ApplicationUser> GetUserByCode(string code)
        {
            return (await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Code == code))!;
        }
        public async Task<ApplicationUser> GetUserByCodeAsync(string code)
        {
            using var context =  _dbContextFactory.CreateDbContext();
            return (await context.ApplicationUsers.FirstOrDefaultAsync(x => x.Code == code))!;
        }
        public void Update(ApplicationUser user)
        {
            _context.ApplicationUsers.Update(user);
        }

        public async Task<bool> UpdateAsync(ApplicationUser user)
        {
            using var context = _dbContextFactory.CreateDbContext();
            context.Attach(user);
            context.ApplicationUsers.Update(user);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<ApplicationUser> GetUserByQrCode(string qrCode)
        {
            return (await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.QRCode == qrCode))!;
        }

        public async Task<List<string>> GetUserIdsByCodes(List<string> codes)
        {
            var users = await _context.ApplicationUsers.ToListAsync();
            return users.Where(x => codes.Contains(x.Code!)).Select(x=>x.Id).ToList();
        }

        public async Task<bool> SaveAllChange()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CheckUserByCode(string code)
        {
            return await _context.ApplicationUsers.AnyAsync(x => x.Code == code);
        }

        public async Task<List<ApplicationUser>> GetApplicationUsers()
        {
            return await _context.ApplicationUsers.ToListAsync();
        }

        public async Task<List<ApplicationUser>> GetUsersByLineCode(int lineCode)
        {
            return await _context.ApplicationUsers
                .Where(x => x.LineCode == lineCode)
                .ToListAsync();
        }

        public async Task<List<ApplicationUser>> GetApplicationUsers(string userName)
        {
            return await _context.ApplicationUsers.Where(x => x.UserName!.Contains(userName)).ToListAsync();
        }

        public async Task<List<ApplicationUser>> GetApplicationUsersByCodes(List<string> codes)
        {
            var users = await _context.ApplicationUsers.ToListAsync();
            return users.Where(x => codes.Contains(x.Code!)).ToList();
        }

        public async Task<List<ApplicationUser>> GetApplicationUsersByCodesAsync(List<string> codes)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var users = await context.ApplicationUsers.ToListAsync();
            return users.Where(x => codes.Contains(x.Code!)).ToList();
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return _mapper.Map<List<UserDto>>(await context.ApplicationUsers.ToListAsync());
        }

        public async Task<bool> UpdateLineCodeAsync(string userCode, int lineCode)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var user = await context.ApplicationUsers.FirstOrDefaultAsync(x => x.Code == userCode);
            if (user != null && user.LineCode!=lineCode)
            {
                user.LineCode = lineCode;
                return await context.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<List<ApplicationUser>> GetApplicationUsersAsync()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.ApplicationUsers.ToListAsync();
        }

        public async Task<PagedList<UserDto>> GetUsers(UserParams userParams, List<string> codes)
        {
            var users = _context.ApplicationUsers
                .AsNoTracking()
                .OrderBy(x => x.Code)
                .ToList();

            if(codes.Count > 0 && !userParams.IsAll)
            {
                users = users.Where(x => codes.Contains(x.Code!)).ToList();
            }

            if (userParams.MaChuyen != null && userParams.MaChuyen != 0)
            {
                users = users.Where(x => x.LineCode == userParams.MaChuyen).ToList();
            }

            if (!string.IsNullOrEmpty(userParams.SoThe))
            {
                users = users.Where(x => x.Code!.Contains(userParams.SoThe)).ToList();
            }

            if (!string.IsNullOrEmpty(userParams.Username))
            {
                users = users.Where(x => x.FullName!.Contains(userParams.Username)).ToList();
            }

            if (userParams.IsAssigned == true)
            {
                users = users.Where(x => x.Assignments1.Any(x => x.Date.Date == userParams.Date)).ToList();
            }

            if (userParams.IsAssigned == false)
            {
                users = users.Where(x => !x.Assignments1.Any(x => x.Date.Date == userParams.Date)).ToList();
            }

            return await PagedList<UserDto>.CreateAsync(
                users.AsQueryable().AsNoTracking().ProjectTo<UserDto>(_mapper.ConfigurationProvider),
                userParams.PageNumber,
                userParams.PageSize
            );
        }
    }
}
