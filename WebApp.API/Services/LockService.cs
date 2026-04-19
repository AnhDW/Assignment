using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Entities;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class LockService : ILockService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public LockService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Add(Lock lockEntity)
        {
            _context.Locks.Add(lockEntity);
        }

        public async Task<bool> CheckLock(DateTime date, string userId)
        {
            var lockEntity = await _context.Locks.FirstOrDefaultAsync(x => x.UserId == userId && x.DateLock.Date==date.Date);
            if (lockEntity == null)
            {
                return false;
            }
            return lockEntity.IsLocked;
        }

        public void Delete(Lock lockEntity)
        {
            _context.Locks.Remove(lockEntity);
        }

        public async Task<Lock> GetLock(DateTime date, string userId)
        {
            return (await _context.Locks.FirstOrDefaultAsync(x => x.DateLock == date.Date && x.UserId == userId))!;
        }

        public void Update(Lock lockEntity)
        {
            _context.Locks.Update(lockEntity);
        }
    }
}
