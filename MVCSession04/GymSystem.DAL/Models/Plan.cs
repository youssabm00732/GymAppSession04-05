using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Models
{
    public class Plan : BaseEntity
    {

        public string Name { get; set; } = null!; // m4 3ayzo b null .. momken a3mlha [required] by data annotation 
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public bool IsActive { get; set; }

        #region Navigational property 
        public ICollection<MemberShip> memberShips { get; set; } = new HashSet<MemberShip>();
        #endregion
    }
}
