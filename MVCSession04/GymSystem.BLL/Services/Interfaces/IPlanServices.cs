using GymSystem.BLL.Common;
using GymSystem.BLL.VeiwModels.PlanViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Interfaces
{
    public interface IPlanServices
    {
        // For Get (Retern ViewModel)
        public Task<UpdatePlanViewModel> GetPlanToUpdateAsync(int PlanId, CancellationToken ct);

        // For Post -> h5zn Model Fel Database 
        public Task<Result> UpdatePlanAsync(int PlanID, UpdatePlanViewModel model, CancellationToken ct);
    }
}
