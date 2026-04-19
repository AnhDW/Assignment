using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class IpLineService : IIpLineService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public IpLineService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Add(IpLine ipLine)
        {
            _context.IpLines.Add(ipLine);
        }

        public async Task<bool> CheckIpLine(string ip, int lineCode)
        {
            return await _context.IpLines.AnyAsync(x=>x.Ip==ip && x.LineCode == lineCode);
        }

        public void Delete(IpLine ipLine)
        {
            _context.IpLines.Remove(ipLine);
        }

        public async Task<IpLine> GetIpLine(int lineCode)
        {
            return (await _context.IpLines.FindAsync(lineCode))!;
        }

        public async Task<IpLine> GetIpLine(string ip)
        {
            return (await _context.IpLines.FirstOrDefaultAsync(x => x.Ip == ip))!;
        }

        public async Task<List<IpLineDto>> GetIpLines()
        {
            return _mapper.Map<List<IpLineDto>>(await _context.IpLines.ToListAsync());
        }

        public void Update(IpLine ipLine)
        {
            _context.IpLines.Update(ipLine);
        }
    }
}
