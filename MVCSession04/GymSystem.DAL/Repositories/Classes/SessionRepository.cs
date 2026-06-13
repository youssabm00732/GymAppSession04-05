using GymSystem.DAL.Contexts;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        #region Dependancy Injection 
        private readonly GymDbContext dbContext;
        public SessionRepository(GymDbContext dbContext):base(dbContext) // 34an abasi ll Generic Repo.. (m4 fahem awi)
        {
            this.dbContext = dbContext;
        }
        #endregion

        public async Task<IEnumerable<Session>> GetAllSessionWithTrainerAndCategoryAsync(CancellationToken ct)
        {
            var Sessions = dbContext.Sessions.AsNoTracking().Include(x => x.trainer).Include(x => x.category);

            return await Sessions.ToListAsync(ct);
        }

        public Task<int> GetCountOfBookedSlotAsync(int SessionId, CancellationToken ct)
        {
            return dbContext.bookings.AsNoTracking().CountAsync(s => s.SessionId == SessionId); 
        }

        public async Task<Session> GetSessionByIdWithTrainerAndCategoryAsync(int SessionId, CancellationToken ct)
        {
            var Sessions = dbContext.Sessions.Include(x => x.trainer).Include(x => x.category).FirstOrDefaultAsync(x => x.Id == SessionId);

            return await Sessions;
        }
    }
}
