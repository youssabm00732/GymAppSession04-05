using AutoMapper;
using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.VeiwModels.SessionViewModels;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Classes
{
    public class SessionServices : ISessionService
    {
        #region Dependancy Injection 
        // IunitOfWork 34an nklm al repos aly btklm al Database 
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public SessionServices(IUnitOfWork unitOfWork , IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }


        #endregion

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct)
        {
            // Session Time Validations  
            if (model.EndDate <= model.StartDate) return Result.Validation("End Date Must Be After Start Date"); // w kda kda validation return false l2ne 3amlha kda hnak fel Class Result 
            if (model.StartDate < DateTime.Now.AddSeconds(-30)) return Result.Validation("Start Date Must Be In The Future "); ;

            // search 3la al Trainer l2no SessionViewModel hyb3t feh TrainerId , CategoryId (fa hgib al Trainers al awl)
            var TrainerRepo = unitOfWork.GetReopsitory<Trainer>(); // obj mn Trainer Repo 
            // search 3la al Trainer nfso 
            var Trainer = await TrainerRepo.GetById(model.TrainerId, ct);

            if (Trainer == null) return Result.NotFound("Trainer Is Not Found");

            // nfs al Klam fel Category belzbt 
            var CategoryRepo = unitOfWork.GetReopsitory<Category>();
            var category = await CategoryRepo.GetById(model.CategoryId, ct);
            if (category is null) return Result.NotFound("Category Is Not Found");


            // belnsba ll Session fa h7wl ViewModel -> Model bel AutoMapper .. (wm4 3arf leh 7wlna ViewModel -> Model m4 mfrod al 3ks)
            var Session = mapper.Map<CreateSessionViewModel, Session>(model);

            // hnady 3la al Generic Repo <Session>
            var SessionRepo = unitOfWork.GetReopsitory<Session>();
            SessionRepo.Add(Session); // m4 fahem de leh 

            var RowEffected = await unitOfWork.CompleteAsync(); // Kam row affected

            return RowEffected > 0 ? Result.Ok() : Result.Fail("Fail To Create Session");
        }

        // to get all sessions 
        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct)
        {
            // get sessions 
            var Sessions = await unitOfWork.sessionRepository.GetAllSessionWithTrainerAndCategoryAsync(ct);
            // find Trainer for Each Session 
            if (!Sessions.Any()) return null;
            //if (Sessions == null)
            //    return Enumerable.Empty<SessionViewModel>();

            Sessions = Sessions.OrderByDescending(x => x.StartDate);

            // ana gbt al Object aly feh al session bel trinar + category => al viewmodel 3ayz bs al TrainerName , CatigoryName

            // fa 3ayz a7wl mn model l veiwModel (btri2a manual -> feh tri2a asmha AutoMapper)
            //var MappedSessions = Sessions.Select(s => new SessionViewModel()
            //{
            //    // Manual Map.. 
            //});

            var MappedSessions = mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(Sessions);
            /*
              map de function fel Mapper 5asa bel T7wel bta5od 3 7gat 
              1 - IEnumerable<Session> = type1 
              2 - IEnumerable<SessionViewModel> = type1 hyt7wl l view model 
              3 - basily al object aly h4t8l 3leh wna b7wl = Sessions  (al obj da lazem ykon feh kol al Property aly fel Model aw al VeiwModel 34an y3rf y map)
             */


            // 
            foreach (var Session in MappedSessions)
            {
                Session.AvailableSlots = Session.Capacity - await unitOfWork.sessionRepository.GetCountOfBookedSlotAsync(Session.Id, ct);
                // capacity - aly 7agzen al sessions = avilable slots 
            }
            return MappedSessions;
            // Find Catgory for each Session 

            #region Problem 
            /*
              fel index -> al Card feha info ll tariner wel Category bel Adafa l M3lomat al Session tb hgib info 
              al trainer wel Catigory azay 34an a3rdhom ? 
              - al Generic Repo mfha4 include() fa m4 h3rf ast5dmha 
              - lw 3mlt foreach 3la al trainer w b3d kda ast5dmt FirstOrDefult (TrainerId = Id) yhd5lni f n+1 problem .. any f kol lfa bel foreach h3ml request w da 8lt
             */
            #endregion

            #region Solution 
            /*
              a3ml spasfic repo ll session 
              feha functions m5sosa bel logic bta3ha bganb al CRUD aly fel Generic Repo kda kda 
              w ast5dm al repo da fel service 3nde hna 
             
              yb2a kda al Generic Repo m4 hynf3na f 7alt al Get All 
             */
            #endregion
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoryForDropDownAsync(CancellationToken ct = default)
        {
            // h get al Category model
            var Category = await unitOfWork.GetReopsitory<Category>().GetAll(false, ct);
            // h map al Model into CategorySelectViewModel 34an agib al Category name bs (AutoMapper)
            return mapper.Map<IEnumerable<Category>, IEnumerable<CategorySelectViewModel>>(Category);
        }

        public async Task<SessionViewModel> GetSessionById(int SessionId, CancellationToken ct)
        {
            // hgib al Session bel Id Bta3ha -> a3ml Map mn Session TO SessionViewModel 
            var Session = await unitOfWork.GetReopsitory<Session>().GetById(SessionId,ct);
            return mapper.Map<Session, SessionViewModel>(Session);
            
        }

        public async Task<SessionViewModel> GetSessionByIdAsync(int SessionId, CancellationToken ct)
        {
            var Session = await unitOfWork.sessionRepository.GetSessionByIdWithTrainerAndCategoryAsync(SessionId, ct);

            if (Session is null) return null;

            var MapSession = mapper.Map<Session, SessionViewModel>(Session);

            MapSession.AvailableSlots = MapSession.Capacity - await unitOfWork.sessionRepository.GetCountOfBookedSlotAsync(MapSession.Id, ct);

            return MapSession;
        }

        // 5asa bel Get of Update Session 
        public async Task<UpdateSessionViewModel> GetSessionToUpdateAsync(int SessionId, CancellationToken ct)
        {
            var Session = await unitOfWork.GetReopsitory<Session>().GetById(SessionId, ct);

            if (Session is null) return null;

            // if Session is not Valid to Update => h3ml Private function in same Class w astd3iha hna 
            if (!await IsSessionValidForUpdateAsync(Session, ct)) return null;

            // if Session is valid to Update 
            return mapper.Map<Session, UpdateSessionViewModel>(Session);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            // h get al Trainers model
            var Trainer = await unitOfWork.GetReopsitory<Trainer>().GetAll(false,ct);
            // h map al Model into TrainerSelectViewModel 34an agib al Trainer name bs (AutoMapper)
            return mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerSelectViewModel>>(Trainer);
        }

        // remove Session according to id 
        public async Task<Result> RemoveSessionAsync(int SessionId, CancellationToken ct)
        {
            // Get Session Repo
            var Repo = unitOfWork.GetReopsitory<Session>();
            var Session = await Repo.GetById(SessionId, ct); // Get Session Acc Id
            // Validations
            if (Session is null) return Result.NotFound("Session Is Not Found");
            if (Session.EndDate >= DateTime.Now) return Result.Fail("Can Not Delete A Session That Has Not Yet Ended");

            var Booked = await unitOfWork.sessionRepository.GetCountOfBookedSlotAsync(SessionId, ct);

            if (Booked > 0) return Result.Fail("Can Not Delete Sessions That Has Bookings");

            Repo.Delete(SessionId);

            var EffectedRows = await unitOfWork.CompleteAsync();
            return EffectedRows > 0 ? Result.Ok() : Result.Fail("Fail To Remove Session");
        }

        // 5asa bel Post of Update Session 
        public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            // hat al Session al 5asa bel ID awl 7aga 
            var SessionRepo =  unitOfWork.GetReopsitory<Session>();
            var Session = await SessionRepo.GetById(id, ct);

            // if Session is not Exist 
            if (Session is null) return Result.NotFound("Session Is Not Found");

            if (Session.StartDate <= DateTime.Now) return Result.Fail("Can Not Edit A Session That Has Elready Started");

            
            var Booked = await unitOfWork.sessionRepository.GetCountOfBookedSlotAsync(id, ct);
            if (Booked > 0) return Result.Fail("Can Not Edit A Session That Has Booked Slots");

            if (model.EndDate <= model.StartDate) return Result.Validation("End Date Must Be After Start Date");
            if (model.StartDate <= DateTime.Now) return Result.Validation("Start Date Must Be In The Future");

            // Check 3la al Trainer Bel Mra 
            var TrainerRepo = unitOfWork.GetReopsitory<Trainer>(); 
            
            var Trainer = await TrainerRepo.GetById(model.TrainerId, ct);

            if (Trainer == null) return Result.NotFound("Trainer Is Not Found");

            Session.UpdatedAt = DateTime.Now;
            mapper.Map(model, Session); // al model aly anta b3to mn al ViewModel aly gylk mn al Browser -> session model bel updates aly feh
            SessionRepo.Update(Session); // yt5zn fel Database bel Update bta3o 

            var EffectedRows = await unitOfWork.CompleteAsync();
            return EffectedRows > 0 ? Result.Ok() : Result.Fail("Fail To Create Session");
        }

        private async Task<bool> IsSessionValidForUpdateAsync(Session session , CancellationToken ct)
        {
            if (session.StartDate <= DateTime.Now) return false;

            var Booked = await unitOfWork.sessionRepository.GetCountOfBookedSlotAsync(session.Id, ct);
            return Booked == 0;
        }
    }
}
