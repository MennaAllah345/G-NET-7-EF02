using Azure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_EF02
{
    public class Attendee
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        // One-to-One
        public Badge Badge { get; set; }
    }
}
