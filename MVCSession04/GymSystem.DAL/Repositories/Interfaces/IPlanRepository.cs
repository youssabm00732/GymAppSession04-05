using GymSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {
        #region Already in Generic interface -> IGenericRepository 
        //Task<IEnumerable<Plan>> GetAll(bool istracked, CancellationToken ct = default);
        ///*
        //   make IEnumrable -> 34an lma a5od al 7aga momken arg3ha bra7te f dectionary aw list aw haset 3ady
        //   bool istracked -> 34an a track al object bta3e a4ofo tracked wla la 
        //   CancellationToken ct -> lw al request twl fa b2t3o 
        // */
        //Task<Plan?> GetById(int id, CancellationToken ct);

        //void Add(Plan plan);
        //void Update(Plan plan);
        //void Delete(int id);

        //Task<int> CompleteAsync(); // SaveChanges()  
        #endregion

        #region For Special interface (queries for Plan model only)

        #endregion
    }
}
