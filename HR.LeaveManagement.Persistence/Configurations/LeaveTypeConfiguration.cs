using HR.LeaveManagement.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Persistence.Configurations;

public class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
{
    public void Configure(EntityTypeBuilder<LeaveType> builder)
    {
        builder.HasData(
                new LeaveType
                {
                    Id = 1,
                    Name = "Annual Leave",
                    DefaultDays = 20,
                    DateCreated = DateTime.Now,
                    DateModified = DateTime.Now
                }
                //new LeaveType
                //{
                //    Id = 2,
                //    Name = "Sick Leave",
                //    DefaultDays = 10,
                //    DateCreated = DateTime.Now,
                //    DateModified = DateTime.Now
                //}
            );
        //here Name field is for database level validation
        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
    }
}