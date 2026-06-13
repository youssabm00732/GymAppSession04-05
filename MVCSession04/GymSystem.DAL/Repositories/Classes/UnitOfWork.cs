using GymSystem.DAL.Contexts;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        // make Dictioanry for GetReopsitory() .. by4t8l m3ak awl ma t5l2 object mn unit of work 
        private readonly Dictionary<string, object> _Repos = [];
        #region Dependancy Injection 
        private readonly GymDbContext context;
        public UnitOfWork(GymDbContext context)
        {
            this.context = context;
            sessionRepository = new SessionRepository(context);
        }

        public ISessionRepository sessionRepository  {get;}
        #endregion
        public async Task<int> CompleteAsync()
        {
           return await context.SaveChangesAsync();
        }

        public IGenericRepository<TEntity> GetReopsitory<TEntity>() where TEntity : BaseEntity, new()
        {
           var TypeName = typeof(TEntity).Name; // string key of Dictionary

            // lw l2it al old repo mtsgl 3ndy abl kda = a3mlo return 
            if (_Repos.TryGetValue(TypeName, out object OldRepository))
                return (IGenericRepository<TEntity>)OldRepository;

            // lw ml2t4 al key bta3o = a3mlo object gdid w 5zno fel Dictionary 3ndk 
            var NewRepository = new GenericRepository<TEntity>(context);
            _Repos[TypeName] = NewRepository; // 5znto fel Dictionary 7sb al Key bta3o 

            return NewRepository;

            /*
              kda ana momken fel service aktb 
              UnitOfWork.GetReopsitory<ay model 3ndy 3ndo repo>.GetAll() ; 
              wy4t8l 3ady .. kol da b obj wa7d bs mn al Unit of work 
              + a4il kol al repos aly kont mst5dmha bel dependancy injection w7ot mknha obj wa7d bs mn al Unit of work 
             */
        }

        #region GetReopsitory()
        /*
         GetReopsitory() de ana h5l2 gwaha object mn no3 IGenericRepo 
         tb hwa al object da kan byt5l2 fen = fel Dependancy injection container kda : 
          builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

          fa ana hns7o fel DI Container l2n ana m4 hb3t ll Service class generic repo aw 7ta spesific repo object 
          ana hb3tlo object mn al UnitOfWork Class aly gwah al function de aly bt5l2 object mn genericRepo gwaha 

          y3ne bdl ma object mn GenericRepo -> service class 
          b2a obj mn UnitOfWork gwah kol al Repos -> ab3tha ll service class w hwa y5tar al repo aly 3la mzago 
          only one time ber request .. y3ne request 7sl .. lw tlbt kza object fnfs al request = ydene onject wa7d mn al Unit Of Work 
          lw al request 5ls w bd2 request gdid = new object of Unit of Work 

          tb azay h5l2 only one object (ber request) of Generic repo inside GetReopsitory() function ?
           = h3ml Dictionary [key , value] .. value = object 
           b7is mysm74 btkrar al Objects .. w fnfs alw2t y5zn kol al obj bta3t al repos aly 3ndy bdon tkrar 
           fa yb2a m3aya kol al repos .. wlw feh repo gdid = adifo fel Dictionary da 
           fa tb2a al Function m3aha -> kol al obj bta3t al repos m4 mtkrren + lw feh gdid = tdifo 
        */
        #endregion

    }
}
