using GymSystem.DAL.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Models
{
    public class GymUser : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = null!;

        [Required, MaxLength(100), EmailAddress]
        public string Email { get; set; } = null!;

        [Required, MaxLength(11)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must start with 010, 011, 012, or 015.")]
        public string PhoneNumber { get; set; } = null!;

        public DateOnly DateOfBirth { get; set; }
        public Gender gender { get; set; }

        public Address address { get; set; }
    }

    [Owned] // Class m4 hyt map m3aya ll database
    public class Address
    {
        public int BuldingNumber { get; set; }
        [Required, MaxLength(30)]
        public string City { get; set; } = null!;

        [Required, MaxLength(30)]
        public string Street { get; set; } = null!;
    }
}
