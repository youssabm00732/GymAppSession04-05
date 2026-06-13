using GymSystem.DAL.Contexts;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Repositories.Classes
{
    // GenericRepository<TEntity> -> al Class kan mdene error fel awl 34an lazem a7otlo same Condiditon aly mwgod fel IGenericRepository ->   where TEntity : BaseEntity, new()
    public class GenericRepository<TEntity> : IGenericRepository<TEntity>
        where TEntity : BaseEntity, new()
    {

        #region Dependancy Injection 
        private readonly GymDbContext dbContext;
        public GenericRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        #endregion

        public void Add(TEntity item)
        {
            dbContext.Set<TEntity>().Add(item);
        }

        public async Task<int> CompleteAsync()
        {
            return await dbContext.SaveChangesAsync();
        }

        public void Delete(int id)
        {
            var Item = dbContext.Set<TEntity>().FirstOrDefault(p => p.Id == id);
            if (Item is not null)
                dbContext.Set<TEntity>().Remove(Item);
        }

        public async Task<IEnumerable<TEntity>> GetAll(bool istracked, CancellationToken ct = default)
        {
            var Items = istracked ? dbContext.Set<TEntity>() : dbContext.Set<TEntity>().AsNoTracking();
            return await Items.ToListAsync();
        }

        public async Task<TEntity?> GetById(int id, CancellationToken ct)
        {
            var Item = await dbContext.Set<TEntity>().FirstOrDefaultAsync(p => p.Id == id);
            return Item;
        }

        public void Update(TEntity item)
        {
            dbContext.Set<TEntity>().Update(item);
        }
        // For MemberService 
        public async Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool IsTracked = false, CancellationToken ct = default)
        {
            var Items = IsTracked ? dbContext.Set<TEntity>() : dbContext.Set<TEntity>().AsNoTracking();
            return await Items.FirstOrDefaultAsync(predicate, ct);
        }

        // for MemberServices 
        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AnyAsync(predicate, ct);
        }
    }
}
