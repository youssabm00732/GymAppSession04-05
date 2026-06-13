using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Models
{
    public class HealthRecord : BaseEntity
    {
        public decimal Weight { get; set; }
        public decimal Height { get; set; }
        [Required, MaxLength(5)]
        public string BloodType { get; set; }
        [MaxLength(500)]
        public string? Note { get; set; }

        #region Navigational Property 
        public Member member { get; set; } = null!;
        #endregion
        #region fk
        public int MemberId { set; get; }
        #endregion
    }
}
