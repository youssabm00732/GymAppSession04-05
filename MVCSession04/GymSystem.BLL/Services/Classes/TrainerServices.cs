using AutoMapper;
using AutoMapper.Execution;
using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.VeiwModels.SessionViewModels;
using GymSystem.BLL.VeiwModels.TrainerViewModels;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Classes;
using GymSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        #region Dependancy Injection 
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public TrainerServices(IUnitOfWork unitOfWork , IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        #endregion

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainers(CancellationToken ct)
        {
            var Trainers = await unitOfWork.GetReopsitory<Trainer>().GetAll(false ,ct);

            if (!Trainers.Any()) return [];

            // dispaly -> trainer model into VeiwModel Using Auto Mapper 

            var MappedTrainer = mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(Trainers);

            return MappedTrainer;
        }

        public async Task<bool> CreatTrainers(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainerRepo = unitOfWork.GetReopsitory<Trainer>();

            var mappedTrainer = mapper.Map<CreateTrainerViewModel, Trainer>(model);

            trainerRepo.Add(mappedTrainer);

            var result = await unitOfWork.CompleteAsync();

            return result > 0;

        }

        public async Task<TrainerViewModel> GetTrainerByIdAsync(int TrainerId, CancellationToken ct)
        {
            // Get all trainers .. then get by id 
            var Trainer = await unitOfWork.GetReopsitory<Trainer>().GetById(TrainerId, ct);
            if (Trainer is null) return null;
            // convert Model -> View Model 
            var MappedTrainer = mapper.Map<Trainer, TrainerViewModel>(Trainer);
            // Return View Model 
            return MappedTrainer;
        }

        // Update (Get) -> bb3t viewmodel ll view 34an ytmle bel data from user  
        public async Task<TrainerToUpdateViewModel> GetTrainerToUpdateAsync(int TrainerId, CancellationToken ct)
        {
            
            var Trainer = await unitOfWork.GetReopsitory<Trainer>().GetById(TrainerId, ct);
            if (Trainer is null) return null;

            return mapper.Map<Trainer, TrainerToUpdateViewModel>(Trainer);
            
        }

        // Update (Post) -> bgib viewmodel w a7wlo l model w a5zno 3ndy fel Database 
        public async Task<Result> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            // get all trainers .. and then get trainer by id 
            var TrainerRepo = unitOfWork.GetReopsitory<Trainer>();
            var Trainer = await TrainerRepo.GetById(id, ct);

            // validations 
            if (Trainer is null) return Result.NotFound("Trainer Is Not Found");

            // viewmodel -> model 
            mapper.Map(model, Trainer);
            // update Model in database and saveCahnges() 
            TrainerRepo.Update(Trainer);
            var EffectedRows = await unitOfWork.CompleteAsync();

            return EffectedRows > 0 ? Result.Ok() : Result.Fail("Fail To Create Trainer");
        }

        public async Task<Result> RemoveTrainerAsync(int TrainerId, CancellationToken ct)
        {
            // hgib Kol al Trainer .. by id 
            var TrainerRepo = unitOfWork.GetReopsitory<Trainer>();
            var Trainer = await TrainerRepo.GetById(TrainerId, ct);

            // validations 
            if (Trainer is null) return Result.NotFound("Trainer Is Not Found");
            // Delete Trainer from Database 
            TrainerRepo.Delete(TrainerId);

            var EffectedRows = await unitOfWork.CompleteAsync();
            return EffectedRows > 0 ? Result.Ok() : Result.Fail("Fail To Remove Trainer");
        }

        public async Task<TrainerViewModel> GetTrainerById(int TrainerId, CancellationToken ct)
        {
            // Get Trainer by id 
            var Trianer = await unitOfWork.GetReopsitory<Trainer>().GetById(TrainerId, ct);

            // model -> ViewModel 
            return mapper.Map<Trainer, TrainerViewModel>(Trianer);

        }
    }
}
