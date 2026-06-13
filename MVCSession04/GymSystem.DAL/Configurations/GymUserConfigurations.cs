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
    // 3mlto Generic 34an feh two models by Extendo mn al GymUser .. fa hy applay nfs al Configrations 3la al atnen (Member - Trainer)
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                    .HasColumnType("varchar")
                    .HasMaxLength(50);

            builder.Property(X => X.Email)
                   .HasColumnType("varchar")
                   .HasMaxLength(100);

            builder.OwnsOne(x => x.address, Address =>
            {
                Address.Property(a => a.Street)
                       .HasColumnName("Street")
                       .HasColumnType("varchar")
                       .HasMaxLength(30);

                Address.Property(a => a.City)
                       .HasColumnType("varchar")
                       .HasColumnName("City")
                       .HasMaxLength(30);

                Address.Property(a => a.BuldingNumber)
                       .HasColumnName("BuildingNumber");
            });


            builder.Property(X => X.PhoneNumber)
                   .HasColumnType("varchar")
                   .HasMaxLength(11);

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.PhoneNumber).IsUnique();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("GymUser_EmailCheck", "Email LIKE '_%@_%._%'");
                t.HasCheckConstraint("GymUser_PhoneCheck", "[PhoneNumber] LIKE '010%' OR [PhoneNumber] LIKE '011%' OR [PhoneNumber] LIKE '012%' OR [PhoneNumber] LIKE '015%'");
            });
        }
    }
}
