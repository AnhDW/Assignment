using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class AdditionalOutputService : IAdditionalOutputService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AdditionalOutputService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> contextFactory)
        {
            _context = context;
            _mapper = mapper;
            _contextFactory = contextFactory;
        }

        public void Add(AdditionalOutput additionalOutput)
        {
            _context.AdditionalOutputs.Add(additionalOutput);
        }

        public async Task<List<AdditionalOutput>> AdditionalOutputs()
        {
            return await _context.AdditionalOutputs.ToListAsync();
        }

        public async Task<bool> CheckAdditionalOutput(string productCode, int lineCode, DateTime date)
        {
            return await _context.AdditionalOutputs.AnyAsync(x => x.ProductCode == productCode && x.LineCode == lineCode && x.Date == date);
        }

        public async Task<List<AdditionalOutput>> GetByLine(int lineCode, DateTime date)
        {
            return await _context.AdditionalOutputs.Where(x => x.LineCode == lineCode && x.Date == date).ToListAsync();
        }

        public async Task<bool> CheckIsComfirm(string productCode, int lineCode, DateTime date)
        {
            var result = await _context.AdditionalOutputs.FindAsync(productCode, lineCode, date);
            return result!.IsConfirm;
        }

        public async Task<bool> CheckLeaveLock(string productCode, int lineCode, DateTime date)
        {
            var result = await _context.AdditionalOutputs.FirstOrDefaultAsync(x => x.ProductCode == productCode && x.LineCode == lineCode && x.Date == date);
            return result!.LeaveLock;
        }

        public void Delete(AdditionalOutput additionalOutput)
        {
            _context.AdditionalOutputs.Remove(additionalOutput);
        }

        public async Task<AdditionalOutput> GetAdditionalOutput(string productCode, int lineCode, DateTime date)
        {
            return (await _context.AdditionalOutputs.FindAsync(productCode, lineCode, date))!;
        }
        public async Task<AdditionalOutput> GetAdditionalOutputAsync(string productCode, int lineCode, DateTime date)
        {
            using var context = _contextFactory.CreateDbContext();
            return (await context.AdditionalOutputs.FindAsync(productCode, lineCode, date))!;
        }

        public async Task<List<AdditionalOutputDto>> GetAdditionalOutputs()
        {
            return _mapper.Map<List<AdditionalOutputDto>>(await _context.AdditionalOutputs.ToListAsync());
        }

        public void Update(AdditionalOutput additionalOutput)
        {
            _context.AdditionalOutputs.Update(additionalOutput);
        }
    }
}
