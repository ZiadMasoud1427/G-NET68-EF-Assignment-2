using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment_15.Models
{
    public class OrganizerProfile
    {
        public int Id { get; set; }
        public string Biography { get; set; }
        public string Website { get; set; }
        public string Logo { get; set; }
        public Organizer Organizer { get; set; }
        [ForeignKey(nameof(Organizer))]
        public int OrganizerId { get; set; }
     
    }
}
