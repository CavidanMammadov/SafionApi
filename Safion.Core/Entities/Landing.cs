using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Landing
    {
        public int LandingId { get; set; }
        public string LandingTitle { get; set; }
        public string LandingHighlight { get; set; }
        public string LandingDescription { get; set; }
        public string LandingImage { get; set; }
        public DateTime LandingCreatedAt { get; set; } = DateTime.Now;
    }
}
