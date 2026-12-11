using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_02_Assignment.Models
{
    internal class Badge
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public DateTime IssuedDate { get; set; }
        public BadgeTier Tier { get; set; }
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }
}
