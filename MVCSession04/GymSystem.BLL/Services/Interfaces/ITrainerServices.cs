using GymSystem.BLL.Common;
using GymSystem.BLL.VeiwModels.SessionViewModels;
using GymSystem.BLL.VeiwModels.TrainerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Interfaces
{
    public interface ITrainerServices
    {
        public Task<IEnumerable<TrainerViewModel>> GetAllTrainers(CancellationToken ct);

        public Task<bool> CreatTrainers(CreateTrainerViewModel model, CancellationToken ct = default);

        public Task<TrainerViewModel> GetTrainerByIdAsync(int TrainerId, CancellationToken ct);

        public Task<TrainerToUpdateViewModel> GetTrainerToUpdateAsync(int TrainerId, CancellationToken ct);
        
        public Task<Result> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct);

        // for Post -> Delete Trainer from Database 
        public Task<Result> RemoveTrainerAsync(int TrainerId, CancellationToken ct);

        // for Get -> h3rd veiwmodel ll user abl ma a3ml Delete 
        
        public Task<TrainerViewModel> GetTrainerById(int TrainerId, CancellationToken ct);
    }
}
