using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;

namespace WebApp.API.Services.IServices
{
    public interface ILineDiagramScheduleService
    {
        Task<PagedList<LineDiagramScheduleDto>> GetLineDiagramSchedules(LineDiagramScheduleParams lineDiagramScheduleParams);
        Task<LineDiagramSchedule> GetLineDiagramSchedule(long id);
        Task<List<LineDiagramSchedule>> GetLineDiagramSchedule(int lineCode, DateTime time);
        Task<bool> CheckLineDiagramSchedule(int lineCode, string productCode, DateTime date);
        void Add(LineDiagramSchedule lineDiagramSchedule);
        void Update(LineDiagramSchedule lineDiagramSchedule);
        void Delete(LineDiagramSchedule lineDiagramSchedule);
    }
}
