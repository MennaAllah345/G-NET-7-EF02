using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_EF02
{
    public class Event
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public DateTime StartDate { get; set; }

        // One-to-Many (Organizer)
        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }

        // Self Relationship
        public int? ParentEventId { get; set; }
        public Event ParentEvent { get; set; }

        public List<Event> Sessions { get; set; } = new();
    }
}
