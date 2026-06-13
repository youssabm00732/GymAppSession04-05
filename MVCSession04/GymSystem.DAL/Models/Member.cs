using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Models
{
    public class Member : GymUser
    {
        // note ana b5zn al path bta3 al sora as ano string lakn al sora nfsha fel WWWroot 
        public string? Photo { get; set; } = null!;

        #region Navigational Property 
        public HealthRecord healthRecord { get; set; } = null!;
        public ICollection<MemberShip> memberShips { get; set; } = new HashSet<MemberShip>();
        public ICollection<Booking> bookings { get; set; } = new HashSet<Booking>();
        #endregion

    }
}
