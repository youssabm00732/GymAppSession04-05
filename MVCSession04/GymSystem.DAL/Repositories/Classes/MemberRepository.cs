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
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {



        #region Dependancy Injection 
        // h5le al repo yt3aml m3 al Context .. fa hgblo object 5arge mn al Context da gwa al Ctor bta3 al repo
        private readonly GymDbContext dbContext;
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
        #endregion

        #region Already Implemnted in GenericRepository 
        //public void Add(Member member)
        //{
        //    dbContext.members.Add(member);
        //}

        //public async Task<int> CompleteAsync()
        //{
        //    return await dbContext.SaveChangesAsync();
        //}

        //public void Delete(int id)
        //{
        //    var member = dbContext.members.FirstOrDefault(p => p.Id == id);
        //    if (member is not null)
        //        dbContext.members.Remove(member);
        //}

        //public async Task<IEnumerable<Member>> GetAll(bool istracked, CancellationToken ct = default)
        //{
        //    var members = istracked ? dbContext.members : dbContext.members.AsNoTracking();
        //    return await members.ToListAsync();
        //}

        //public async Task<Member?> GetById(int id, CancellationToken ct)
        //{
        //    var member = await dbContext.members.FirstOrDefaultAsync(p => p.Id == id);
        //    return member;
        //}

        //public void Update(Member member)
        //{
        //    dbContext.members.Update(member);
        //} 
        #endregion

        #region Implemnt New Featurs from spacific interfce 

        #endregion
    }
}
