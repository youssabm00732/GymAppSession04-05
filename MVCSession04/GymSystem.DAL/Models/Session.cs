using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Models
{
    public class Session : BaseEntity
    {
        public string Description { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        #region Navigationl Property 
        // 1 trainer has M sessions 
        public Trainer trainer { get; set; } = null!;
        public Category category { get; set; } = null!;

        public ICollection<Booking> bookings { get; set; } = new HashSet<Booking>();
        #endregion

        #region Fk 
        public int TrainerId { get; set; }
        public int CategoryId { get; set; }
        #endregion
    }
}
