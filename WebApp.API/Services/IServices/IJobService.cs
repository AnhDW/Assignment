using WebApp.API.Dtos;
using WebApp.API.Entities;

namespace WebApp.API.Services.IServices
{
    public interface IJobService
    {
        Task<List<JobDto>> GetJobs();
        Task<Job> GetJob(int id);
        Task<bool> CheckNameJob(string nameJob);
        void AddJob (Job job);
        void UpdateJob (Job job);
        void DeleteJob (Job job);

    }
}
