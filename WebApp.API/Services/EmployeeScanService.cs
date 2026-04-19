using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class EmployeeScanService : IEmployeeScanService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EmployeeScanService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(EmployeeScan employeeScan)
        {
            _context.EmployeeScans.Add(employeeScan);
        }

        public void AddRange(IEnumerable<EmployeeScan> employeeScans)
        {
            _context.EmployeeScans.AddRange(employeeScans);
        }

        public async Task<bool> CheckUserScanTime(string userCode, bool isIn)
        {
            var userScan = await _context.EmployeeScans
                .Where(x => x.UserCode == userCode)
                .ToListAsync();
            if (userScan.Count == 0)
            {
                return true;
            }

            if(!userScan.Any())
            {
                return false;
            }

            if (isIn)
            {
                var latestScan = userScan.OrderByDescending(x => x.CheckIn).First();
                return (DateTime.Now - (latestScan.CheckIn ?? DateTime.Now)).TotalMinutes > 2;
            }
            else
            {
                var latestScan = userScan.OrderByDescending(x => x.CheckOut).First();
                return (DateTime.Now - (latestScan.CheckOut ?? DateTime.MinValue)).TotalMinutes > 2;
            }
        }

        public void Delete(EmployeeScan employeeScan)
        {
            _context.EmployeeScans.Remove(employeeScan);
        }

        public void DeleteRange(IEnumerable<EmployeeScan> employeeScans)
        {
            _context.EmployeeScans.RemoveRange(employeeScans);
        }

        public async Task<List<EmployeeScanDto>> GetAll()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.EmployeeScans.ProjectTo<EmployeeScanDto>(_mapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<EmployeeScan> GetEmployeeScan(long id)
        {
            return (await _context.EmployeeScans.FindAsync(id))!;
        }

        public async Task<EmployeeScan> GetEmployeeScanByRecentTimes(string userCode)
        {
            return (await _context.EmployeeScans
                .Where(x => x.UserCode == userCode)
                .OrderByDescending(x => x.CheckIn)
                .FirstOrDefaultAsync())!;
        }

        public async Task<PagedList<EmployeeScanDto>> GetEmployeeScans(EmployeeScanParams employeeScanParams)
        {
            var query = _context.EmployeeScans.AsQueryable();


            if(employeeScanParams.UserName != null )
            {
                query = query.Where(x => x.User.FullName.ToLower().Contains(employeeScanParams.UserName.ToLower()));
            }

            if (employeeScanParams.UserCode != null)
            {
                query = query.Where(x => x.UserCode.Contains(employeeScanParams.UserCode));
            }

            if(employeeScanParams.LineCode != null )
            {
                query = query.Where(x => x.LineCode == employeeScanParams.LineCode);
            }

            if(employeeScanParams.FromLineCode != null)
            {

            }

            if(employeeScanParams.ToLineCode != null)
            {

            }

            if(employeeScanParams.Date != null )
            {
                query = query.Where(x => x.Date.Date == employeeScanParams.Date);
            }

            if (employeeScanParams.PropertyName != null)
            {
                query = query.OrderByDynamic(employeeScanParams.PropertyName, employeeScanParams.Ascending ?? true);
            }

            return await PagedList<EmployeeScanDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<EmployeeScanDto>(_mapper.ConfigurationProvider),
                employeeScanParams.PageNumber,
                employeeScanParams.PageSize);
        }

        public async Task<List<EmployeeScan>> GetEmployeeScans()
        {
            return await _context.EmployeeScans.ToListAsync();
        }

        public async Task<List<EmployeeScan>> GetEmployeeScansByDateAsync(DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.EmployeeScans.Where(x => x.Date == date).ToListAsync();
        }

        public async Task<List<EmployeeScan>> GetEmployeeScansByLineAsync(int lineCode, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.EmployeeScans.Where(x => x.LineCode == lineCode && x.Date == date).ToListAsync();
        }

        public async Task<List<EmployeeScan>> GetEmployeeScansJoinTheLineAsync(int lineCode, DateTime dateTime)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.EmployeeScans.Where(x => x.LineCode == lineCode && x.Date == dateTime.Date && x.CheckIn <= dateTime && (x.CheckOut == null || x.CheckOut >= dateTime)).ToListAsync();
            return result;
        }

        public async Task<List<EmployeeScan>> GetEmployeeScanByUserCodesAndDate(List<string> userCodes, DateTime dateTime)
        {
            var result = await _context.EmployeeScans.AsNoTracking().ToListAsync();
            result = result.Where(x => userCodes.Contains(x.UserCode) && x.Date == dateTime.Date).ToList();
            return result;
        }

        public async Task<List<EmployeeScan>> GetEmployeeScanByUserLineCodesAndDate(List<UserLineCodeDto> userLineCodes, DateTime dateTime)
        {
            var result = await _context.EmployeeScans.AsNoTracking().Where(x => 
            userLineCodes.Any(ul => ul.UserCode == x.UserCode && ul.LineCode == x.LineCode) && x.Date == dateTime.Date).ToListAsync();
            return result;
        }

        public async Task<List<EmployeeScan>> GetEmployeeScansLeaveTheLineAsync(List<string> userCodes, DateTime dateTime)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.EmployeeScans.AsNoTracking().ToListAsync();
            result = result.Where(x => userCodes.Contains(x.UserCode) && x.Date == dateTime.Date && x.CheckIn <= dateTime && (x.CheckOut == null || x.CheckOut >= dateTime)).ToList();
            return result;
        }

        public async Task<bool> IsIn(string userCode)
        {
            var employeeScans = await _context.EmployeeScans.Where(x => x.Date == DateTime.Now.Date && x.UserCode == userCode).ToListAsync();
            if(!employeeScans.Any())
            {
                return false;
            }
            var maxCheckIn = employeeScans.Max(x => x.CheckIn); 
            var maxCheckOut = employeeScans.Max(x => x.CheckOut);

            return (maxCheckIn ?? DateTime.MinValue) > (maxCheckOut ?? DateTime.MinValue);
        }

        public void Update(EmployeeScan employeeScan)
        {
            _context.EmployeeScans.Update(employeeScan);
        }

        public void UpdateRange(IEnumerable<EmployeeScan> employeeScans)
        {
            _context.EmployeeScans.UpdateRange(employeeScans);
        }

        public Task<bool> CheckEmployeeScanExists(string userCode, int lineCode, DateTime date)
        {
            return _context.EmployeeScans.AnyAsync(x => x.UserCode == userCode && x.Date == date.Date && x.LineCode == lineCode);
        }

        public Task<EmployeeScan> GetMinCheckInByUserAndDate(string userCode, int lineCode, DateTime date)
        {
            return _context.EmployeeScans
                .Where(x => x.UserCode == userCode && x.Date == date.Date && x.CheckIn != null && x.LineCode == lineCode)
                .OrderBy(x => x.CheckIn)
                .FirstOrDefaultAsync()!;
        }

        public async Task<PagedList<EmployeeScanDto>> GetEmployeeScans(EmployeeScanParams employeeScanParams, List<string> userCodes, List<string> userCodesByFromLineCode)
        {
            var query = await _context.EmployeeScans.Include(x => x.User).ToListAsync();

            if (employeeScanParams.UserName != null)
            {
                query = query.Where(x => x.User.FullName.ToLower().Contains(employeeScanParams.UserName.ToLower())).ToList();
            }

            if (employeeScanParams.UserCode != null)
            {
                query = query.Where(x => x.UserCode.Contains(employeeScanParams.UserCode)).ToList();
            }

            if (employeeScanParams.Date != null)
            {
                query = query.Where(x => x.Date.Date == employeeScanParams.Date).ToList();
            }

            if (employeeScanParams.PropertyName != null)
            {
                query = query.OrderByDynamic(employeeScanParams.PropertyName, employeeScanParams.Ascending ?? true).ToList();
            }

            if (employeeScanParams.LineCode != null)
            {
                query = query.Where(x => x.LineCode == employeeScanParams.LineCode || userCodes.Contains(x.UserCode)).ToList();
            }

            if (employeeScanParams.FromLineCode != null)
            {
                query = query.Where(x => userCodesByFromLineCode.Contains(x.UserCode)).ToList();
            }

            if (employeeScanParams.ToLineCode != null)
            {
                query = query.Where(x => x.LineCode == employeeScanParams.ToLineCode).ToList();
            }

            return await PagedList<EmployeeScanDto>.CreateAsync(
                query.AsQueryable().AsNoTracking().ProjectTo<EmployeeScanDto>(_mapper.ConfigurationProvider),
                employeeScanParams.PageNumber,
                employeeScanParams.PageSize);
        }
    }
}
