using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using System;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AssignmentService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(Assignment assignment1)
        {
            _context.Assignments1.Add(assignment1);
        }

        public void Delete(long id)
        {
            _context.Assignments1.Remove(_context.Assignments1.Find(id)!);
        }

        public async Task<Assignment> GetAssignment(long id)
        {
            return (await _context.Assignments1.FindAsync(id))!;
        }

        public async Task<Assignment> GetAssignmentById(long id)
        {
            return (await _context.Assignments1.FindAsync(id))!;
        }

        public async Task<PagedList<AssignmentDto>> GetAssignments(Assignment1Params assignment1Params)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var assignments1 = context.Assignments1
                .AsNoTracking()
                .Where(x=>x.Date.Date == assignment1Params.Ngay.Date).Include(x=>x.User)
                .OrderBy(x=>x.TenTram)
                .ThenBy(x=>x.MaCongDoan)
                .ThenByDescending(x=>x.IsDefault)
                .ToList();

            if(assignment1Params.MaSanPham != null)
            {
                assignments1 = assignments1.Where(x => x.MaSanPham == assignment1Params.MaSanPham).ToList();
            }

            if(assignment1Params.SoDoChuyen != null)
            {
                assignments1 = assignments1.Where(x => x.SdcId == assignment1Params.SoDoChuyen).ToList();
            }

            if(assignment1Params.MaChuyen != null)
            {
                assignments1 = assignments1.Where(x => x.MaChuyen == assignment1Params.MaChuyen).ToList();
            }

            if(assignment1Params.TenTram != null)
            {
                assignments1 = assignments1.Where(x => x.TenTram.Contains(assignment1Params.TenTram)).ToList();
            }

            if (assignment1Params.SoThe != null)
            {
                assignments1 = assignments1.Where(x => x.SoThe.Contains(assignment1Params.SoThe)).ToList();
            }

            if(assignment1Params.TenCongDoan != null)
            {
                assignments1 = assignments1.Where(x => x.TenCongDoan!.Contains(assignment1Params.TenCongDoan)).ToList();
            }

            if (assignment1Params.IsDefault != null)
            {
                assignments1 = assignments1.Where(x => x.IsDefault == assignment1Params.IsDefault).ToList();
            }

            if(assignment1Params.Stt != null)
            {
                assignments1 = assignments1.Where(x => x.Stt == assignment1Params.Stt).ToList();
            }

            if (assignment1Params.CapBac != null)
            {
                assignments1 = assignments1.Where(x => x.CapBac == assignment1Params.CapBac).ToList();
            }

            if(assignment1Params.ThoiGian != null)
            {
                assignments1 = assignments1.Where(x => x.ThoiGian == assignment1Params.ThoiGian).ToList();
            }

            if (assignment1Params.IsSplit != null)
            {
                if (assignment1Params.IsSplit == true)
                {
                    assignments1 = assignments1.GroupBy(x => x.TenCongDoan).Where(g => g.Any(x => !x.IsDefault)).SelectMany(g => g).ToList();
                }
                else
                {
                    assignments1 = assignments1.GroupBy(x => x.TenCongDoan).Where(g => !g.Any(x => !x.IsDefault)).SelectMany(g => g).ToList();

                }
            }

            return await PagedList<AssignmentDto>.CreateAsync(
                assignments1.AsQueryable().ProjectTo<AssignmentDto>(_mapper.ConfigurationProvider),
                assignment1Params.PageNumber,
                assignment1Params.PageSize);
        }

        public async Task<bool> CheckAssignmentsForTheDay(int maChuyen, string maSanPham, DateTime date)
        {
            return await _context.Assignments1.AnyAsync(
                x => x.MaSanPham == maSanPham
                && x.MaChuyen== maChuyen
                && x.Date.Date == date.Date);
        }

        public async Task<List<Assignment>> GetAssignmentByTram(string soPhieu, string tenTram, DateTime dateTime)
        {
            return await _context.Assignments1.Where(
                x => x.SoPhieu == soPhieu
                && x.TenTram == tenTram
                && x.StartTime.Date == dateTime.Date).ToListAsync();
        }

        public async Task<List<AssignmentDto>> GetAssignmentByUser(string code)
        {
            return _mapper.Map<List<AssignmentDto>>(await _context.Assignments1.Where(x => x.SoThe == code).ToListAsync());
        }

        public async Task<List<AssignmentDto>> GetAssignmentsForTheDay(Assignment1Params assignment1Params)
        {
            return await _context.Assignments1
                .AsNoTracking()
                .Where(
                x => x.MaChuyen == assignment1Params.MaChuyen
                && x.Date.Date == assignment1Params.Ngay)
                .OrderBy(x => x.TenTram)
                .ProjectTo<AssignmentDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<List<AssignmentDto>> GetAssignmentsForSeveralDays(int lineCode,DateTime startDate, DateTime endDate, AssignmentsForSeveralDayParams assignmentParams)
        {
            var query = _context.Assignments1
                .AsNoTracking()
                .Where(
                x => x.MaChuyen == lineCode
                && x.Date.Date >= startDate
                && x.Date.Date <= endDate);
                
            if (assignmentParams.SoThe != null)
            {
                query = query.Where(x=>x.SoThe == assignmentParams.SoThe);
            }
            return await query.OrderBy(x => x.Date.Date)
                .ThenBy(x => x.TenTram).ThenBy(x=>x.Id)
                .ProjectTo<AssignmentDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public void Update(Assignment assignment1)
        {
            _context.Assignments1.Update(assignment1);
        }

        public async Task<Dictionary<DateTime, int>> GetUserWorkTime(string userCode, bool isDefault)
        {
            var assignments = await _context.Assignments1
                .Where(x => x.SoThe == userCode && 
                x.IsDefault == isDefault).OrderBy(x=>x.StartTime.Date)
                .ToListAsync();

            if (assignments.Count == 0)
            {
                return new Dictionary<DateTime, int>();
            }

            var groupedAssignments = assignments
                .GroupBy(x => x.StartTime.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    StartTimeMin = g.Min(x => x.StartTime),
                    EndTimeMax = g.Max(x => x.EndTime),
                    Line = g.Select(x=>x.MaChuyen).FirstOrDefault()
                })
                .ToList();

            var result = new Dictionary<DateTime, int>();

            var lunchBreakStart = DateTime.Today.AddHours(12);
            var lunchBreakEnd = DateTime.Today.AddHours(13);
            var lunchBreakDuration = lunchBreakEnd - lunchBreakStart;
            foreach (var item in groupedAssignments)
            {
                var line = item.Line;
                var totalHours = (item.EndTimeMax - item.StartTimeMin).TotalHours;
                if (item.StartTimeMin < lunchBreakEnd && item.EndTimeMax > lunchBreakStart)
                {
                    if (item.StartTimeMin < lunchBreakStart && item.EndTimeMax > lunchBreakEnd)
                    {
                        totalHours -= lunchBreakDuration.TotalHours;
                    }
                    else if (item.StartTimeMin < lunchBreakStart && item.EndTimeMax <= lunchBreakEnd)
                    {
                        totalHours -= (item.EndTimeMax - lunchBreakStart).TotalHours;
                    }
                    else if (item.StartTimeMin >= lunchBreakStart && item.EndTimeMax > lunchBreakEnd)
                    {
                        totalHours -= (lunchBreakEnd - item.StartTimeMin).TotalHours;
                    }
                    else if (item.StartTimeMin >= lunchBreakStart && item.EndTimeMax <= lunchBreakEnd)
                    {
                        totalHours -= (item.EndTimeMax - item.StartTimeMin).TotalHours;
                    }
                }

                result[item.Date] = (int)totalHours;
            }

            return result;
        }

        public async Task<List<string>> GetUserCodesByAssignment(DateTime date, int lineCode)
        {
            var assignments = await _context.Assignments1.Where(x=>x.MaChuyen == lineCode && x.StartTime.Date == date.Date).ToListAsync();

            var userCodes = assignments.Select(x=>x.SoThe).Distinct().ToList();

            return userCodes;
        }

        public async Task<List<string>> GetProductCodeByDate(DateTime date, int lineCode)
        {
            var assignments = await _context.Assignments1.Where(x=>x.Date.Date == date.Date && x.MaChuyen == lineCode).ToListAsync();
            return assignments.Select(x => x.MaSanPham).Distinct().ToList();
        }

        public async Task<List<Assignment>> GetAssignments()
        {
            return await _context.Assignments1.ToListAsync();
        }

        public async Task<int> GetAssignmentNotDefault(int lineCode, string tenTram, string productCode, string processCode, DateTime date)
        {
            var assignments = await _context.Assignments1.Where(x => 
            x.MaChuyen == lineCode 
            && x.TenTram == tenTram
            && x.MaSanPham == productCode
            && x.MaCongDoan == processCode 
            && !x.IsDefault 
            && x.Date.Date == date).ToListAsync();
            var tong = 0;
            foreach (var assignment in assignments)
            {
                tong += assignment.TachGhep;
            }
            return tong;
        }

        public async Task<Assignment> GetAssignmentIsDefault(int lineCode, string tenTram, string productCode, string processCode, DateTime date)
        {
            return (await _context.Assignments1.FirstOrDefaultAsync(x => 
            x.MaChuyen == lineCode
            && x.TenTram == tenTram
            && x.MaSanPham == productCode
            && x.MaCongDoan == processCode
            && x.IsDefault
            && x.Date.Date == date))!;
        }

        public void UpdateRange(List<Assignment> assignments)
        {
            _context.Assignments1.UpdateRange(assignments);
        }

        public async Task<List<Assignment>> GetAssignments(int lineCode, string productCode, DateTime dateTime)
        {
            var assignments = _context.Assignments1
                .Where(x => x.MaChuyen == lineCode
                && x.MaSanPham == productCode
                && x.Date == dateTime.Date);
            return await assignments.ToListAsync();
        }
        public async Task<List<Assignment>> GetAssignmentsAsync(int lineCode, string productCode, DateTime dateTime)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var assignments = _context.Assignments1
                .Where(x => x.MaChuyen == lineCode
                && x.MaSanPham == productCode
                && x.Date == dateTime.Date);
            return await assignments.ToListAsync();
        }
        public void AddRange(List<Assignment> assignments)
        {
            _context.Assignments1.AddRange(assignments);
        }

        public async Task<List<Assignment>> GetWorkingPositionByUserCode(string userCode, DateTime date)
        {
            return (await _context.Assignments1
                .Where(x => x.SoThe == userCode && x.Date == date.Date && x.EndTime >= date)
                .ToListAsync())!;
        }

        public async Task<List<Assignment>> GetLoanAssignments(string userCode, DateTime date)
        {
            return (await _context.Assignments1
                .Where(x => x.SoThe == userCode && x.Date == date.Date)
                .OrderBy(x=>x.MaChuyen)
                .ToListAsync())!;
        }

        public async Task<List<string>> GetMigrationUserCode(DateTime date, int lineCode)
        {
            return (await _context.Assignments1
                .Where(x=> x.ThuocChuyen == lineCode && x.MaChuyen != lineCode && x.Date.Date == date.Date)
                .Select(x=>x.SoThe)
                .ToListAsync());
        }

        public async Task<List<Assignment>> GetLoanAssignments(string userCode, int lineCode, DateTime date)
        {
            return (await _context.Assignments1
                .Where(x => x.SoThe == userCode 
                && x.MaChuyen != lineCode 
                && x.Date == date.Date)
                .OrderBy(x => x.MaChuyen)
                .ToListAsync())!;
        }

        public async Task<bool> CheckUserAssignment(string userCode, DateTime date)
        {
            return await _context.Assignments1.AsNoTracking().AnyAsync(
                x => x.SoThe == userCode && x.Date.Date == date.Date);
        }

        public async Task<List<Assignment>> GetAssignments(string userCode, int lineCode, string productCode, DateTime dateTime)
        {
            var assignments = _context.Assignments1
                .Where(x => x.SoThe == userCode
                && x.MaChuyen == lineCode
                && x.MaSanPham == productCode
                && x.Date == dateTime.Date);
            return await assignments.ToListAsync();
        }

        public async Task<List<Assignment>> GetAssignments(DateTime date, string soPhieu)
        {
            var assignments = _context.Assignments1
                            .Where(x => x.Date == date
                            && x.SoPhieu == soPhieu);
            return await assignments.ToListAsync();

        }

        public async Task<List<Assignment>> GetAssignments(string userCode, DateTime dateTime)
        {
            var assignments = _context.Assignments1
                .Where(x => x.SoThe == userCode
                && x.Date == dateTime.Date);
            return await assignments.ToListAsync();
        }

        public async Task<bool> CheckUserAssignment(string userCode, int lineCode, DateTime date)
        {
            return await _context.Assignments1.AnyAsync(x => x.SoThe == userCode 
            && x.ThuocChuyen == lineCode 
            && x.Date.Date == date.Date 
            && x.LeaveCode == null);
        }

        public async Task<bool> CheckAssignmentsUserByDayAsync(string userCode, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.Assignments1.AnyAsync(x => x.SoThe == userCode && x.Date == date.Date);
        }

        public async Task<List<Assignment>> GetAssignmentsThuocChuyen(int lineCode, DateTime date)
        {
            return await _context.Assignments1.Where(x=>x.ThuocChuyen == lineCode && x.Date.Date == date).ToListAsync();
        }
        public async Task<List<Assignment>> GetAssignments(int lineCode, DateTime date)
        {
            return await _context.Assignments1.Where(x => x.MaChuyen == lineCode && x.Date.Date == date).ToListAsync();
        }

        public async Task<List<Assignment>> GetAssignmentsByDate(DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.Assignments1.Where(x=>x.Date.Date==date.Date).ToListAsync();
        }
        public async Task<List<Assignment>> GetAssignmentsByOrtherLineAsync(int lineCode, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.Assignments1.Where(x => x.Date == date && x.MaChuyen == lineCode && x.ThuocChuyen != lineCode).ToListAsync();
        }

        public async Task<List<Assignment>> GetAssignmentsByOrtherLineAsync(string productCode, int lineCode, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.Assignments1.Where(x => x.Date == date && x.MaChuyen == lineCode && x.ThuocChuyen != lineCode && x.MaSanPham == productCode).ToListAsync();
        }

        public async Task<bool> UpdateAsync(Assignment assignment)
        {
            using var context = _dbContextFactory.CreateDbContext();
            context.Attach(assignment);
            context.Assignments1.Update(assignment);
            return await context.SaveChangesAsync() > 0;
        }

        public Task<List<Assignment>> GetAssignmentsForEmployeeScan(string userCode, int lineCode)
        {
            return _context.Assignments1.Where(x => x.SoThe == userCode && x.MaChuyen == lineCode && x.Date.Date == DateTime.Now.Date).ToListAsync();
        }
    }
}
