using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EF_Core_02_Assignment.Models
{
    [Table("EventOrganizers")]
    internal class Organizer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string OrganizerName { get; set; }

        [MaxLength(150)]
        public string? CompanyName { get; set; }

        public bool IsVerified { get; set; }

        public ICollection<Event> Events { get; set; } = new List<Event>();

        public OrganizerProfile? Profile { get; set; }

    }
}
