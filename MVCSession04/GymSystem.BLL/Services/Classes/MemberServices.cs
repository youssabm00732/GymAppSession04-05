using AutoMapper;
using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.VeiwModels.MemberVeiwModels;
using GymSystem.BLL.VeiwModels.SessionViewModels;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Classes
{
    public class MemberServices : IMemberServices
    {

        #region Dependancy Injection for Connect wit Context 
        //private readonly IGenericRepository<Member> memberRepository;
        //private readonly IGenericRepository<MemberShip> membershipRepository;
        //private readonly IGenericRepository<Plan> planRepository;
        //private readonly IGenericRepository<HealthRecord> healthRecordRepository;
        //private readonly IGenericRepository<Booking> bookoingRepository;

        //public MemberServices(IGenericRepository<Member> MemberRepository, IGenericRepository<MemberShip> membershipRepository, IGenericRepository<Plan> PlanRepository, IGenericRepository<HealthRecord> HealthRecordRepository, IGenericRepository<Booking> BookoingRepository)
        //{
        //    //this.memberRepository = MemberRepository;
        //    //this.membershipRepository = membershipRepository;
        //    //planRepository = PlanRepository;
        //    //healthRecordRepository = HealthRecordRepository;
        //    //bookoingRepository = BookoingRepository;
        //}
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public MemberServices(IUnitOfWork unitOfWork , IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        #endregion

        #region GET Functions 

        /*
          al functions de dorha anha tst2bl al Model w t4t8l 3leh ka logic .. w b3d kda bt return aly hya 3yzah 
          mn al model da fel VeiwModel .. wel hdf an yb2a 3nde page msln zy al Details 
          feha kol part leh al Data al 5asa bta3to aly btt3rd ll user 
         */

        #region 1 
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await unitOfWork.GetReopsitory<Member>().GetAll(false, ct);
            if (!members.Any()) return [];

            // else .. model member -> VeiwModel 
            var memberVeiwModel = members.Select(m => new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.PhoneNumber,
                Photo = m.Photo,
                Gender = m.gender.ToString()
            });

            return memberVeiwModel;
        }
        /*
          1 - get all Members -> from Database .. fa hstd3i al Context bel Dependancy Injection gwa ctor MemberServices .. 34an at3aml m3 al Context 
           (hgibha mn al Database 3n tri2 al IGenericRepository<Member>  .. whwa al Repo aly gwah kol al Quiers aly t5os al Member )

          2 - h check an feh data ll Member asln wla la 
          3 - lw feh = h7wl al Model -> Veiw Model 34an a3rd al Spesifec property aly 3ayz a3rdha mn al Model kolo 
          4 - return al Veiw Model 
         */
        #endregion

        #region 2 
        public async Task<MemberViewModel> GetMemberDetailsAsync(int MemberId, CancellationToken ct = default)
        {
            // Member 
            var member = await unitOfWork.GetReopsitory<Member>().GetById(MemberId, ct); // GetById gabt al Id Bta3 al Member .. l2n fel IGenericRepository function GetById  w3ndy function de fel GenericRepository Class al GetById <memebr> 3ady
            if (member is null) return null;

            var MemberVM = new MemberViewModel()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.PhoneNumber,
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Gender = member.gender.ToString(),
                Address = $"{member.address.BuldingNumber} - {member.address.City} - {member.address.Street}"
            };
            //MemberShip

            //var ActiveMemberShip = await membershipRepository.GetById(MemberId); // Erorr 
            var ActiveMemberShip = await unitOfWork.GetReopsitory<MemberShip>().FirstOrDefaultAsync(mb => mb.MemberId == MemberId && mb.EndDate > DateTime.Now, false, ct);

            if (ActiveMemberShip is not null)
            {
                // lw feh Membership yb2a feh plan l2n al plan mrbota bel Memberhip (property f gdwl al membership -> planId)
                var ActivePlan = await unitOfWork.GetReopsitory<Plan>().GetById(ActiveMemberShip.PlanId, ct); // hna al GetById a4t8lt brdo ..  l2n fel IGenericRepository function GetById  w3ndy function de fel GenericRepository Class al GetById <Mempership> .. w gbt mn gwah al PlanId (membership.palnId)
                                                                                            // ana ast5dmt fo2 IGenericRepository<Plan> PlanRepository .. 34an at3aml m3 al PlanRepo

                MemberVM.PlanName = ActivePlan?.Name;
                MemberVM.MembershipStartDate = ActiveMemberShip.CreatedAt.ToShortDateString();
                MemberVM.MembershipEndDate = ActiveMemberShip.EndDate.ToShortDateString();
            }
            return MemberVM;
        }
        /*
          3ayza Member + Membership + Plan 
          1 - htgib byanat al Member 3ady .. hgibha mn al Database 3n tri2 al IGenericRepository<Member>  .. whwa al Repo aly gwah kol al Quiers aly t5os al Member 
          2 - check feh data fel Memebr rg3alk mn al DB wla la 
          3 - lw feh member -> fa ana h7wl al Member model da -> VeiwModel 
              (w7ot al Data aly 3ayz t3rdha ll member gwa al VeiwModel Object aly ht3mlo)
        ====================================================================================
        3ayz a3rd 7gat al Membership (startDate - endDate) .. lw ft7t page al Details hla2i bynat al member (gbnaha) + al (Membership (startDate - endDate)) hngbha
        
         4 - hgib bynat al MemberShip zy ma kont bgib bynat al Member .. bs hkt4f !! 
             mfe4 7aga tgbli al Data bta3t al MemberShip .. ana 3ndy 7aga btgib al Member data bs aly hya .. IGenericRepository<Member> MemberRepository) .. fa b2dr agib 7agt al Member bs 
            Sol is : 
           IGenericRepository<MemberShip> membershipRepository -> inside Ctor bel Dependancy Injection 
           leh ?? = 34an at3aml m3 al Functions aly gwa al Interface aly tt3aml m3 al MemberShip .. zy GetAll() msln 

         5 - var ActiveMemberShip = await membershipRepository.GetById(MemberId); 
             kda y3ne hgib al MemberShip bta3t al Member bel tri2a de .. bs hydene error hna tb leh ? 
         
           l2n hna await membershipRepository.GetById(MemberId); -> GetById() bt serch bel (Id of MemberShip) 
           wna aly m3aya fel Function in paramter (MemberId)
          
          fa ana 3ayz a2olo .. al MemberId aly gwa al Membership == MemberId aly fel Paramter .. a3mlha azay b2aa ?? 
          hl ana 3ndy function gwa al IGenericRepository bt3ml kda = l2 
          
          asln al Relation ben al Member -> MemberShip is 1 : 1 .. fa a7sn any ast5dm Function .. FirstOrDefult()
          bs FirstOrDefult() de built-in query btgib al First or defult awl 7aga bt match al Condition (f table mo3yn) .. y3ne bkarn 7aga b 7aga f nfs al table 
          wna hna bkarn MemberId aly gwa al Membership == MemberId // fa da logic .. m4 mn nfs al table l2 
         
          fa al FirstOrDefult() ana 3ayz a3mlha override w adeha ana al logic bta3e = t4t8l 4o8lha wtgble al first or defult 
          fa k2ni h3ml ovverride leha w7ot leha al logic bta3e 34an t4t8l (hnbasilha al logic gwa al service fa t4t8l)
          y3ne hdeha FirstorDefult(Exprisson Logic) fel service bta3te 

          tb eh al Exprisson logic da -> al FirstorDefult bta5od mne pridecate w t return bool lw al Condetion is true 
          fa ana h3ml nfs al Klam belzbt .. bs h5li al Pridicate da Generic .. b7is adelo membership y4t8l .. adelo member y4t8l w ykran 3ayde 
          fa 22dr a karn al MemberId aly gwa al Membership == MemberId

          tb h3ml kda azay ? 
          1- in IGenericRepository make a function -> Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity , bool>> predicate , bool IsTracked = false , CancellationToken ct = default);
          inside MemberService : 
          var ActiveMemberShip = await membershipRepository.FirstOrDefaultAsync(Expression) .. abasy ana al Exprssion da fel Service y4t8l wel Expression da Generic .. y3ne bset membership -> firstordefult ht4t8l membership 
          
          2- h implemnt al function de gwa al GenericRepository :

             public async Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool IsTracked = false, CancellationToken ct = default)
        {
            var Items = IsTracked ? dbContext.Set<TEntity>() : dbContext.Set<TEntity>().AsNoTracking();
            return await Items.FirstOrDefaultAsync(predicate , ct);
        }
          note : 
          FirstOrDefaultAsync -> b2t tfr2 3n al 3adya .. l2n al 3adya ana b7ddlha model mo3yn t4t8l 3leh 
          lakn de ana bdeha al expression (of any model) .. whya t4t8l 3leh 

         var ActiveMemberShip = await membershipRepository.FirstOrDefaultAsync(mb => mb.MemberId == MemberId); // not error 
         mb => mb.MemberId == MemberId) -> al expression a4t8l 
         karn al MemberId aly gwa al Membership == MemberId
         */
        #endregion

        #region 3
        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int MemberId, CancellationToken ct = default)
        {
            var Record = await unitOfWork.GetReopsitory<HealthRecord>().FirstOrDefaultAsync(p => p.MemberId == MemberId, false, ct);
            if (Record is null) return null;

            return new HealthRecordViewModel()
            {
                Weight = Record.Weight,
                Height = Record.Height,
                BloodType = Record.BloodType,
                Note = Record.Note
            };
        }
        /*
          - m7tag agib repo ll healthrecord 34an agib ay bynat mn al Model da = fa b3mlo fo2 fel ctor bel DB injection 
          - 3ayz agib al HealthRecord bel MemberId .. fa hast5dm al FirstorDefultAsync() aly 3mltha 
          (mst5dmt4 .GetById() -> l2ne m4 h get al MemberId)
         */
        #endregion

        #region 4
        public async Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int MemberId, CancellationToken ct = default)
        {
            var UpdateMem = await unitOfWork.GetReopsitory<Member>().GetById(MemberId, ct);
            if (UpdateMem is null) return null;

            //return new MemberToUpdateViewModel()
            //{
            //    Name = UpdateMem.Name,
            //    Email = UpdateMem.Email,
            //    Phone = UpdateMem.PhoneNumber,
            //    Street = UpdateMem.address.Street,
            //    BuildingNumber = UpdateMem.address.BuldingNumber,
            //    Photo = UpdateMem.Photo
            //};

            // model -> View model 
            return mapper.Map<Member, MemberToUpdateViewModel>(UpdateMem);

        }
        /*
           al Update member h3mlo bel MemberId aly hbasih fel Paramter 3ady .. w hst5dm al MemberRepository aly 3mlto fo2 34an at3aml 
           m3 al Member Model 
         */
        #endregion

        #endregion


        #region Post Functions 
        #region 5
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var EmailExist = await unitOfWork.GetReopsitory<Member>().AnyAsync(e => e.Email == model.Email, ct);
            var PhoneExist = await unitOfWork.GetReopsitory<Member>().AnyAsync(e => e.PhoneNumber == model.Phone, ct);

            if (EmailExist || PhoneExist) return false;

            // else = h creat new member fel member model 3ndk fel database 5zno 
            var member = new Member()
            {
                //Name = member.Name , error .. (from model not member)
                Name = model.Name,
                Email = model.Email,
                PhoneNumber = model.Phone,
                DateOfBirth = model.DateOfBirth,
                gender = model.Gender,
                address = new Address()
                {
                    BuldingNumber = model.BuildingNumber,
                    City = model.City,
                    Street = model.Street
                }
            };
            // create health record of member .. lazem tlma h create new member ..l2n CreateMemberViewModel gwah Property Health record 
            var HealthRec = new HealthRecord()
            {
                Weight = model.HealthRecordViewModel.Weight,
                Height = model.HealthRecordViewModel.Height,
                BloodType = model.HealthRecordViewModel.BloodType,
                Note = model.HealthRecordViewModel.Note
            };
            unitOfWork.GetReopsitory<Member>().Add(member); // leh 3mlt add fel MemeberRepository ??

            var result = await unitOfWork.GetReopsitory<Member>().CompleteAsync(); // 3ayz a3rf kam Row effected 
            return result > 0;
        }
        /*
          - awl 7aga ana 3ayz a check an al member aly h3mlo create da mykont mt create 3ndy fel Database abl kda : 
            fa 3ayz a check fel member an al Email da mwgod wla la fa h3ml kda -> var EmailExist = await memberRepository. ?? 
            hna ana m3nde4 function gahza .. da ana 3ayz a search bel Email hwa mwgod 3nde wla l2 ?? 
            fa 3ndy function asmha Any(Expression <Entity>bool predicate) .. bt return bool 3la 7sb al Condition 
            h3ml zy ma 3mlt fel FirstOrDefultAsync() belzbt .. 
            IGenericRepository h3rfha 
            h3mlha implemnt fel GenericRepository Class 
            wst5dmha hna fel Service bta3te 

           1 -  Task<TEntity> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default); 
              al service tb3t al Expression logic (tb3t email aw phone number aw ay 7aga tt check beha w trg3le ya true ya false)

           note .. ana b3ml al 7rka de lma ykon 3nde logic mo3yn 34ayz anfzo 
           fa bst5dm Linq + a3mlo override bel Logic aly ana 3ayzo 34an t4t8l al Linq de 3la mzage 

           2 - in GenericRepository 
              public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AnyAsync(predicate, ct);
        }

        var EmailExist = await memberRepository.AnyAsync(e => e.Email == model.Email);
        
        = 4ayf ana 3mlt logic bel AnyAsync b any 3mltlha override ll behaviorbta3ha b2n h check al Email aly fel member bta3e 
           bel email aly gylk mn al ModelVeiw .. w kman momken a check bnfs al tri2a 3la al Phonenumber whkza 

         */
        #endregion

        #region 6
        public async Task<bool> UpdateMemberDetailsAsync(int Id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetReopsitory<Member>().GetById(Id, ct);
            if (member is null) return false;

            // check Email == Email && Id != member.id -> kda m3nah an al Email kan mwgod abl kda 3nd 7d tany = return false
            // nfs al klam ll phone 
            if (await unitOfWork.GetReopsitory<Member>().AnyAsync(m => m.Email == model.Email && m.Id != Id)) return false;
            if (await unitOfWork.GetReopsitory<Member>().AnyAsync(m => m.PhoneNumber == model.Phone && m.Id != Id)) return false;

            // AnyAsync() -> ast5dmtha tany fel logic hna aho .. lma 3mltlha override ll behavior bta3ha 

            // else b2a a3ml update ll model bta3k bel data aly gyalo mn al VeiwModel 


            member.Email = model.Email;
            member.PhoneNumber = model.Phone;
            member.address.City = model.City;
            member.address.Street = model.Street;
            member.address.BuldingNumber = model.BuildingNumber;

            unitOfWork.GetReopsitory<Member>().Update(member);

            var result = await unitOfWork.GetReopsitory<Member>().CompleteAsync();
            return result > 0;
        }
        /*
         - nfs al fkra abl ma a3ml update lazem a check 3la al Email + PhoneNumber 
           wnta ba3tle id al member aly feh al Data Al adima aly 3ayz a3mlo udated bel Data al gdida 

         fa h get member by id al awl 
        */
        #endregion

        #region 7
        public async Task<bool> DeleteMemberAsync(int MemberId, CancellationToken ct = default)
        {
            // hgib al member 
            var member = await unitOfWork.GetReopsitory<Member>().GetById(MemberId, ct);
            // check feh member fel Database wla la 
            if (member is null) return false;
            // check 3ndo sessions
            var HasFutureSession = await unitOfWork.GetReopsitory<Booking>().AnyAsync(b => b.MemberId == MemberId && b.session.EndDate > DateTime.Now); // ast5dmt al AnyAsync f logic ana 3amlo (lma 3mltlha override 34an ast5dmha ast5dam y5dm al Logic bta3e)
            // lw 3ndo = false 
            if (HasFutureSession) return false;
            // lw m3ndo4 = delete from memebrRepository 
            unitOfWork.GetReopsitory<Member>().Delete(MemberId);

            var result = await unitOfWork.CompleteAsync(); // 3dd al rows effected 
            return result > 0;
        }


        /*
 momken al member ykon mrbot b session aw booking odam fa lw hwa 3aml kda m4 h2dr ams7o , 8ir kda ytms7 3ady 
 - fa ana hst5dm data mn al Booking model 34an kda 3mltlo object fo2 fel Ctor 34an a3rf atklm m3ah lw 3ayz data mno from Database :
  IGenericRepository<Booking> BookoingRepository fo2 fel Ctor 
*/
        #endregion

        public async Task<Result> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            var MemberRepo = unitOfWork.GetReopsitory<Member>();
            var Member = await MemberRepo.GetById(id, ct);

            if (Member is null) return Result.NotFound("Session Is Not Found");

            mapper.Map(model, Member);
            MemberRepo.Update(Member);

            var EffectedRows = await unitOfWork.CompleteAsync();
            return EffectedRows > 0 ? Result.Ok() : Result.Fail("Fail To Create Member");

        }

        public async Task<MemberViewModel> GetMemberById(int MemebrId, CancellationToken ct)
        {
            var Member = await unitOfWork.GetReopsitory<Member>().GetById(MemebrId, ct);
            return mapper.Map<Member, MemberViewModel>(Member);
        }

        public async Task<Result> RemoveMemberAsync(int MemberId, CancellationToken ct)
        {
            
            var MemeberRepo = unitOfWork.GetReopsitory<Member>();
            var Member = await MemeberRepo.GetById(MemberId, ct); 
            // Validations
            if (Member is null) return Result.NotFound("Member Is Not Found");

            MemeberRepo.Delete(MemberId);

            var EffectedRows = await unitOfWork.CompleteAsync();
            return EffectedRows > 0 ? Result.Ok() : Result.Fail("Fail To Remove Member");
        }

        #endregion


    }
}
