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
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        // Connect to Context
        //private GymDbContext dbContext; 
        //public PlanRepository()
        //{
        //    dbContext = new GymDbContext();
        //}

        #region Dependancy Injection

        private GymDbContext dbContext;
        public PlanRepository(GymDbContext _dbContext) : base(_dbContext)
        {
            dbContext = _dbContext;
        }
        #endregion

        #region Already Implemnted in GenericRepository 
        //public void Add(Plan plan)
        //{
        //    dbContext.Plans.Add(plan);
        //}

        //public async Task<int> CompleteAsync()
        //{
        //    return await dbContext.SaveChangesAsync();
        //}

        //public void Delete(int id)
        //{
        //    var result = dbContext.Plans.FirstOrDefault(p => p.Id == id);
        //    if (result is not null)
        //        dbContext.Plans.Remove(result);
        //}

        //public async Task<IEnumerable<Plan>> GetAll(bool istracked, CancellationToken ct = default)
        //{
        //    var plans = istracked ? dbContext.Plans : dbContext.Plans.AsNoTracking();
        //    return await plans.ToListAsync();
        //}

        //public async Task<Plan?> GetById(int id, CancellationToken ct)
        //{
        //    var Plan = await dbContext.Plans.FirstOrDefaultAsync(p => p.Id == id);
        //    return Plan;
        //}

        //public void Update(Plan plan)
        //{
        //    dbContext.Plans.Update(plan);
        //    /*
        //      Update() -> bt3ml outomatic track ll object aly gaylk 
        //      y3ne plan da gylk mn al Controller = no tracked 
        //      fa lw kont ast5dmt 7aga 8ir al Update -> kan hykarn kol 7aga fel object bb3dha .. name = name , id = id ..
        //      wlakn update bt3ml track ll object Automatic .. at4r7t fel EF 
        //     */
        //}

        #endregion

        #region Implemnt New Featurs from spacific interfce 

        #endregion
    }
}
