using GymSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface ISessionRepository:IGenericRepository<Session>
    {
        // trg3 mgmo3t sessions gwaha al trainer info + category info 
        public Task<IEnumerable<Session>> GetAllSessionWithTrainerAndCategoryAsync(CancellationToken ct);

        // trg3le one session bel id bta3ha w feha  al trainer info + category info 
        public Task<Session> GetSessionByIdWithTrainerAndCategoryAsync(int SessionId,CancellationToken ct);

        // de function bt count al Capacity (kam korsi m7goz fel session) = btban brdo al info de fel Card bta3 al session in Session/index page 
        Task<int> GetCountOfBookedSlotAsync(int SessionId, CancellationToken ct);
    }
}
