using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class WhySafion
    {
        public int WhySafionId { get; set; }
        public string WhySafionTitle { get; set; }
        public string WhySafionDesc { get; set; }
        public string WhySafionIcon { get; set; }
        public DateTime WhySafionCreatedAt { get; set; } = DateTime.Now;
    }
}
