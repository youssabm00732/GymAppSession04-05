using AutoMapper;
using GymSystem.BLL.VeiwModels.MemberVeiwModels;
using GymSystem.BLL.VeiwModels.PlanViewModels;
using GymSystem.BLL.VeiwModels.SessionViewModels;
using GymSystem.BLL.VeiwModels.TrainerViewModels;
using GymSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Utilities
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            // h3ml al Configuration bta3te fel Ctor hna 
            CreateMap<Session, SessionViewModel>()
                .ForMember(Dest => Dest.CategoryName , opt =>opt.MapFrom(Src =>Src.category.CategoryName))
                .ForMember(Dest => Dest.TrainerName, opt => opt.MapFrom(Src => Src.trainer.Name));

            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>();
            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();
            CreateMap<Member, MemberToUpdateViewModel>().ReverseMap();
            CreateMap<Member, MemberViewModel>().ReverseMap();
            CreateMap<Trainer, TrainerViewModel>().ReverseMap();
            CreateMap<Trainer, TrainerToUpdateViewModel>().ReverseMap();
            CreateMap<Plan, UpdatePlanViewModel>().ReverseMap();
            CreateMap<CreateTrainerViewModel, Trainer>();
             CreateMap<CreateTrainerViewModel, Trainer>()
    .ForMember(
        dest => dest.address,
        opt => opt.MapFrom(src => new Address
        {
            BuldingNumber = src.BuildingNumber,
            City = src.City,
            Street = src.Street
        }));
        }
    }

    #region Explain 
    /*
      CreateMap<> de function mn al Profile Class 
      m3naha an da Configration by7sl ben al Source = Session 
      ll Destination = SessionViewModel (Aly hytm al T7wil 2leh)
      ReverseMap() 34an lw h7wl mn viewModel -> model (al 3ks y3ne) 
      

      tb lw 3ndy kza Configuration ? 
      = a3ml fel Class da function gwaha al Config .. w nady 3leha fel Ctor bta3 al Class da brdo : 

      private Void MappSession() 
      {
           CreateMap<Session, SessionViewModel>();
      }

     
      note : 
      wel Mapper bykarn kol property hna b hnak .. lw l2a property m4 bt meet al property al na7ya al tanya k type 
      automatic by7ot null 

      wna 3nde f session model : 
       public Trainer trainer { get; set; } = null!;
        public Category category { get; set; } = null!;

      wfel SessionViewModel : 
      public string TrainerName { get; set; } = default!;
        public string CategoryName { get; set; } = default!;

       fa al two property dol != b3d hna w hnak fa al map lehom automatic hyb2a null 
       lazem a3ml 7aga hna fel Confiuration b7is al Automapper y3ml 7sabo : 

       ForMember(Dest => Dest.CategoryName , opt =>opt.MapFrom(Src =>Src.category.CategoryName))
                .ForMember(Dest => Dest.TrainerName, opt => opt.MapFrom(Src => Src.trainer.Name));

       y3ne b2olo al destination (VeiwModel) 3nd al CategoryName 5leh = category.CategoryName aly fle Src (Session Model)
       nfs al Klam fel Trianar 
     */
    #endregion

}
