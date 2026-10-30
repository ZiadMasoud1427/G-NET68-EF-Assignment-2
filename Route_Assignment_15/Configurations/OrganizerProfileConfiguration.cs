using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route_Assignment_15.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment_15.Configurations
{
    public class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
        {
            builder.HasOne(O => O.Organizer)
                   .WithOne(OP => OP.OrganizerProfile)
                   .HasForeignKey<OrganizerProfile>(P => P.OrganizerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
