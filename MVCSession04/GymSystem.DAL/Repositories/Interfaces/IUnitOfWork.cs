using GymSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public IGenericRepository<TEntity> GetReopsitory<TEntity>() where TEntity : BaseEntity, new();
        public Task<int> CompleteAsync(); // 34an mkrr4 f function al SaveChanges wna bst5dm al Repos tany 

        /*
           public IGenericRepository<TEntity> GetReopsitory<TEntity>() where TEntity : BaseEntity, new();

           de funtion bt return lya generic repo -> IGenericRepository<TEntity> 
           dorha an fel service ana btlop al repo msln ay 7aga mho generic .. msln member : 
           UnitOfWork.GetReopsitory<Member>.GetAll() ; 

          fa al function de bt create al repo 7sb mna m7tag fel service 
           zy ma fel Example da creatly al repo of member 34an ast5sm al Quries aly feh b2a 

           tb ana 3mlt al function de leh ?? 
          34an mfdl4 3la kol entity 3ndy a3mlo al repo bta3o manually hna 
          y3ni member -> public IGenericRepo<member> memberRepo {get;}
               plan -> public IGenericRepo<plan> PlanRepo {get;}
          wlw 3mlt entity gdid = hdtr adifo manually al Generic repo bta3o hna .. fa ksa twila 
         */

        // spesific repo (b3rd mno bs => get)
        public ISessionRepository sessionRepository { get; }
    }
}
