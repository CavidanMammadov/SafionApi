using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Advantage
    {
        public int AdvantageId { get; set; }
        public string AdvantageTitle { get; set; }
        public string AdvantageDescription { get; set; }
        public DateTime AdvantageCreatedAt { get; set; } = DateTime.Now;
    }
}
