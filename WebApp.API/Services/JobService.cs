using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class JobService : IJobService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public JobService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void AddJob(Job job)
        {
            _context.Jobs.Add(job);
        }

        public async Task<bool> CheckNameJob(string nameJob)
        {
            return await _context.Jobs.AnyAsync(x => x.Name == nameJob);
        }

        public void DeleteJob(Job job)
        {
            _context.Jobs.Remove(job);
        }

        public async Task<Job> GetJob(int id)
        {
            return (await _context.Jobs.FindAsync(id))!;
        }

        public async Task<List<JobDto>> GetJobs()
        {
            return _mapper.Map<List<JobDto>>(await _context.Jobs.ToListAsync());
        }

        public void UpdateJob(Job job)
        {
            _context.Jobs.Update(job);
        }
    }
}
