using GymSystem.DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Configurations
{
    public class BookingConfigurations : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Ignore(X => X.Id); // Use Id For Search 
            builder.Property(X => X.CreatedAt)
                   .HasColumnName("BookingDate")
                   .HasDefaultValueSql("GETDATE()");

            builder.HasOne(X => X.session)
                   .WithMany(X => X.bookings)
                   .HasForeignKey(X => X.SessionId);

            builder.HasOne(B => B.member)
       .WithMany(M => M.bookings)
       .HasForeignKey(B => B.MemberId)
       .OnDelete(DeleteBehavior.NoAction);

            builder.HasKey(X => new { X.SessionId, X.MemberId }); // PK is an Composite Key btween two Col .
        }
    }
}
