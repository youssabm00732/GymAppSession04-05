using GymSystem.BLL.Common;
using GymSystem.BLL.VeiwModels.SessionViewModels;
using GymSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Interfaces
{
    public interface ISessionService
    {
        public Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct);

        public Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct);

        public Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);
        public Task<IEnumerable<CategorySelectViewModel>> GetCategoryForDropDownAsync(CancellationToken ct = default);
        // session Details 
        public Task<SessionViewModel> GetSessionByIdAsync(int SessionId, CancellationToken ct);
        // session update for Get 
        public Task<UpdateSessionViewModel> GetSessionToUpdateAsync(int SessionId, CancellationToken ct);

        // Session Update for Post 
        public Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct);
        // remove Session 
        public Task<Result> RemoveSessionAsync(int SessionId, CancellationToken ct);

        public Task<SessionViewModel> GetSessionById(int SessionId, CancellationToken ct);

       
    }
}
