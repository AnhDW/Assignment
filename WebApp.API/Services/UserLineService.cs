using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class UserLineService : IUserLineService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UserLineService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Add(UserLine userLine)
        {
            _context.UserLines.Add(userLine);
        }

        public async Task<bool> CheckUserLine(string userCode, int? lineCode)
        {
            return await _context.UserLines.AnyAsync(x => x.UserCode == userCode && x.LineCode == lineCode);
        }

        public void Delete(int id)
        {
            _context.UserLines.Remove(_context.UserLines.Find(id)!);
        }

        public void Delete(UserLine userLine)
        {
            _context.UserLines.Remove(userLine);
        }

        public async Task<List<int>> GetLineCodesByUser(string userCode)
        {
            var result = await _context.UserLines.Where(x=>x.UserCode == userCode).Select(x=> x.LineCode ?? 0 ).ToListAsync();
            return result;
        }

        public async Task<List<string>> GetUserCodesByLine(int lineCode)
        {
            return await _context.UserLines.Where(x => x.LineCode == lineCode).Select(x => x.UserCode).ToListAsync();
        }

        public async Task<UserLine> GetUserLine(int id)
        {
            return (await _context.UserLines.FindAsync(id))!;
        }

        public async Task<UserLine> GetUserLine(string userCode, int? lineCode)
        {
            return (await _context.UserLines.FirstOrDefaultAsync(x => x.UserCode == userCode && x.LineCode == lineCode))!;
        }

        public async Task<PagedList<UserLineDto>> GetUserLines(UserLineParams userLineParams)
        {
            var userLines = _context.UserLines.AsNoTracking().AsQueryable();

            if (userLineParams.UserCode != null) {
                userLines = userLines.Where(x => x.UserCode == userLineParams.UserCode);
            }

            if(userLineParams.LineCode != null)
            {
                userLines = userLines.Where(x => x.LineCode == userLineParams.LineCode);
            }

            return await PagedList<UserLineDto>.CreateAsync(
                userLines.ProjectTo<UserLineDto>(_mapper.ConfigurationProvider),
                userLineParams.PageNumber,
                userLineParams.PageSize
                );
        }

        public async Task<List<UserLineDto>> GetUserLines(string userCode)
        {
            return _mapper.Map<List<UserLineDto>>(await _context.UserLines.Where(x => x.UserCode == userCode).ToListAsync());
        }

        public async Task<List<UserLine>> GetUserLines(string userCode, List<int> lineCodes)
        {
            var result = await _context.UserLines.Where(x=>x.UserCode == userCode).ToListAsync();
            return result.Where(x=>lineCodes.Contains(x.LineCode ?? 0)).ToList();
        }

        public void Update(UserLine userLine)
        {
            _context.UserLines.Update(userLine);
        }
    }
}
