using AutoMapper;
using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.VeiwModels.PlanViewModels;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Classes
{
    public class PlanServices : IPlanServices
    {

        #region Dependancy Injection

        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        public PlanServices(IUnitOfWork unitOfWork , IMapper mapper )
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        #endregion

        // for get -> al hb3t ViewModel ll Browser 
        public async Task<UpdatePlanViewModel> GetPlanToUpdateAsync(int PlanId, CancellationToken ct)
        {
            // get all plans .. then by id 
            var PlansRepo = unitOfWork.GetReopsitory<Plan>();
            var Plan = await PlansRepo.GetById(PlanId, ct);

            // validations 
            if (Plan is null) return null;
            // model -> View model 
            return mapper.Map<Plan, UpdatePlanViewModel>(Plan);
        }

        public async Task<Result> UpdatePlanAsync(int PlanID, UpdatePlanViewModel model, CancellationToken ct)
        {
            // get all Plans -> get paln by id 
            var PlanRepo = unitOfWork.GetReopsitory<Plan>();
            var plan = await PlanRepo.GetById(PlanID, ct);

            // validation 
            if (plan is null) return Result.NotFound("plan Is Not Found");
            //viewmodel -> model
            mapper.Map(model, plan);
            // update in plans model 
            PlanRepo.Update(plan);
            // completeAsync() 
            var EffectedRows = await unitOfWork.CompleteAsync();
            return EffectedRows > 0 ? Result.Ok() : Result.Fail("Fail To Create plan");
        }
    }
}
