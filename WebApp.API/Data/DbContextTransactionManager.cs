using Microsoft.EntityFrameworkCore.Storage;

namespace WebApp.API.Data
{
    public class DbContextTransactionManager : IDisposable
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction _transaction;

        public DbContextTransactionManager(AppDbContext context)
        {
            _context = context;
        }

        public void BeginTransaction()
        {
            if (_transaction == null)
            {
                _transaction = _context.Database.BeginTransaction();
            }
        }
        public void CommitTransaction()
        {
            if (_transaction != null)
            {
                _transaction.Commit();
                _transaction.Dispose();
                _transaction = null;
            }
        }

        public void RollbackTransaction()
        {
            if (_transaction != null)
            {
                _transaction.Rollback();
                _transaction.Dispose();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
        }
    }
}
