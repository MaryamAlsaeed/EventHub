using System;
using System.Collections.Generic;
using System.Text;

namespace EventHub.Models
{
    internal class Event
    {
        public int Id { get; set; }
        public string? Title { get; set; } 
        public string Description { get; set; } 
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }     
        public int MaxAttendees { get; set; }


        // Foreign Key & Navigation Property
        public int OrganizerId { get; set; }     
        public Organizer Organizer { get; set; } = null!;
    }
}
