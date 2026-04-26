using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_EF02
{
    public class Organizer
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public bool IsVerified { get; set; }

        // One-to-One
        public OrganizerProfile Profile { get; set; }

        // One-to-Many
        public List<Event> Events { get; set; } = new();
    }
}
