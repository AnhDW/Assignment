using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;

namespace WebApp.API.Services.IServices
{
    public interface ILineDiagramService
    {
        Task<PagedList<LineDiagramDto>> GetLineDiagrams(List<int?> lineCodes, LineDiagramParams lineDiagramParams);
        Task<List<LineDiagram>> GetListLineDiagram();
        Task<LineDiagramDto> GetLineDiagram(int id);
        Task<LineDiagram> GetLineDiagramById(int id);
        Task<List<LineDiagram>> GetLineDiagramByChuyen(string chuyenId);
        Task<bool> CheckLineDiagramBySDC(string sdcId);
        Task<bool> CheckIsActiveBySDC(string sdcId);
        Task<bool> CheckIsActiveBySDCAsync(string sdcId);
        Task<List<LineDiagram>> GetDiagramIsActiveByLine(List<int?> lineCodes);
        void Add(LineDiagram lineDiagram);
        void Update(LineDiagram lineDiagram);
        void Delete(LineDiagram lineDiagram);
        void Delete(int id);
    }
}
