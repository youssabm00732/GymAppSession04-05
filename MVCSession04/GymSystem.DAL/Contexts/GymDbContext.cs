using GymSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace GymSystem.DAL.Contexts
{
    public class GymDbContext : DbContext
    {
        // make connection string in appsettings.json

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server =. ;database=GymDb03 ;trusted_Connection=true ;trustServerCertificate=true");
        //}

        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        #region DbSets 
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Booking> bookings { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<GymUser> gymUsers { get; set; }
        public DbSet<HealthRecord> healthRecords { get; set; }
        public DbSet<Member> members { get; set; }
        public DbSet<MemberShip> memberShips { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Trainer> trainers { get; set; }

        #endregion
    }
}
