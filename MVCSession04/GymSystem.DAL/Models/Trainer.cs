using GymSystem.DAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Models
{
    public class Trainer : GymUser
    {

        public Specialization specialization { get; set; }
        public DateTime HiringDate { get; set; }

        #region Navigational Property 
        // 1 Trainer has M Sessions 
        public ICollection<Session> sessions { get; set; } = new HashSet<Session>();
        #endregion
    }
}
