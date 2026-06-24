using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class EssenceCard
    {
        public int EssenceCardId { get; set; }
        public int EssenceCardSector { get; set; }
        public string EssenceCardTitle { get; set; }
        public string EssenceCardDescription { get; set; }
        public string EssenceCardIcon { get; set; }
        public DateTime EssenceCardCreatedAt { get; set; } = DateTime.Now;
    }
}
