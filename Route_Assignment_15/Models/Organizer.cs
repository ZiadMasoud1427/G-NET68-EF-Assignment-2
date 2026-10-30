
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment_15.Models
{

    [Table("EventOrganizers")]
    public class Organizer
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(150)]
        public string? CompanyName { get; set; }
        public bool IsVerified { get; set; }
        [InverseProperty(nameof(OrganizerProfile.Organizer))]
        public OrganizerProfile OrganizerProfile { get; set; }
        [InverseProperty(nameof(Event.Organizer))]
        public ICollection<Event> Events { get; set; } = new HashSet<Event>();
    }
}
