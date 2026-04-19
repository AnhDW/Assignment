using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebApp.API.Data;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class DatabaseMaintenanceService : IDatabaseMaintenanceService
    {
        private readonly AppDbContext _context;

        public DatabaseMaintenanceService(AppDbContext context)
        {
            _context = context;
        }

        public void ReorganizeIndexes()
        {
            var tables = _context.Model.GetEntityTypes()
                .Select(t=>t.GetTableName())
                .Distinct().ToList();
            
            foreach (var table in tables)
            {
                string sql = $"ALTER INDEX ALL ON [{table}] REORGANIZE";
                _context.Database.ExecuteSqlRaw(sql);
            }
        }
    }
}
