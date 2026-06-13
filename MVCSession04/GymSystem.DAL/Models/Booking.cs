using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Models
{
    // is third table btween M Session with M Member 
    public class Booking : BaseEntity
    {
        public bool IsAttend { get; set; }

        #region Navigational Property 
        public Member member { get; set; } = null!;
        public Session session { get; set; } = null!;

        #endregion

        #region Fk 
        public int MemberId { get; set; }
        public int SessionId { get; set; }
        #endregion
    }
}
