using GymSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        // TEntity : BaseEntity, new() -> da Condation for Check an al TEntity da is Model 3nde fel Database .. wel Model dymn al Ctor bta3o fady fa 3mlt new()

        Task<IEnumerable<TEntity>> GetAll(bool istracked, CancellationToken ct = default);

        Task<TEntity?> GetById(int id, CancellationToken ct);

        void Add(TEntity item);
        void Update(TEntity item);
        void Delete(int id);

        Task<int> CompleteAsync(); // SaveChanges() 

        // Function FristOrDefult to Service 
        Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool IsTracked = false, CancellationToken ct = default); // h7ot ana fel service al expression da Expression<Func<TEntity , bool>> 3la 7sb al no3 membershio , member = hy4t8l m3ak 4o8l al FirstOrDeult 3ady 

        // Function Any to Service
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
    }
}
