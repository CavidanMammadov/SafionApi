using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Approach
    {
        public int ApproachId { get; set; }
        public string ApproachTitle { get; set; }
        public string ApproachDescription { get; set; }
        public string ApproachIcon { get; set; }
        public DateTime ApproachCreatedAt { get; set; } = DateTime.Now;
    }
}
