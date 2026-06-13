using GymSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        #region For Generic Interface 
        // same 5 Functions in IPlanRepository 
        //Task<IEnumerable<Member>> GetAll(bool istracked, CancellationToken ct = default);

        //Task<Member?> GetById(int id, CancellationToken ct);

        //void Add(Member member);
        //void Update(Member member);
        //void Delete(int id);

        //Task<int> CompleteAsync(); // SaveChanges()  
        #endregion

        #region For Special interface (queries for member model only)
        // New Fearturs 
        #endregion
    }
}
