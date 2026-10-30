using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment_15.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public string BadgeNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public string Tier { get; set; }
        public Attendee Attendee { get; set; }
        [ForeignKey(nameof(Attendee))]
        public int AttendeeId { get; set; }


    }
}
