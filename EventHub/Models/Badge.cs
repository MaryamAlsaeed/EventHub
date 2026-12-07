using System;
using System.Collections.Generic;
using System.Text;

namespace EventHub.Models
{
    internal class Badge
    {
        public int Id { get; set; }
        public string? BadgeNumber { get; set; } 
        public DateTime IssuedDate { get; set; }
        public BadgeTier Tier { get; set; }

        // FKs & Navigation Property
        public int AttendeeId { get; set; }        
        public Attendee Attendee { get; set; }
    }
}
