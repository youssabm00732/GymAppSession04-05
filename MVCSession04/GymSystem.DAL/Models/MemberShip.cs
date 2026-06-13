using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Models
{
    // 1 : m with member & 1 : m with plan
    public class MemberShip : BaseEntity
    {

        public DateTime EndDate { get; set; }

        [NotMapped]
        public bool IsActive => EndDate > DateTime.Now;

        // Status -> property bt get bs without set , and its not Column in database 
        [NotMapped]
        public string Status => IsActive ? "Active" : "Expired"; // 7alt al 3dwya active wla expired 


        #region Navigational Property 
        public Member member { get; set; } = null!;
        public Plan plan { get; set; } = null!;
        #endregion

        #region fk
        public int MemberId { get; set; }
        public int PlanId { get; set; }
        #endregion
    }
}
