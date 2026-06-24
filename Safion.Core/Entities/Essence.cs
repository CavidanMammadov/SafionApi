using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Essence
    {
        public int EssenceId { get; set; }
        public int EssenceSector { get; set; }
        public string EssenceTitle { get; set; }
        public string EssenceDescription { get; set; }
        public string EssenceIcon { get; set; }
        public DateTime EssenceCreatedAt { get; set; } = DateTime.Now;
    }
}
