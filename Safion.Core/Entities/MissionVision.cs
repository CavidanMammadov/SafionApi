using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class MissionVision
    {
        public int MissionVisionId { get; set; }
        public string MissionVisionTitle { get; set; }
        public string MissionVisionDescription { get; set; }
        public string MissionVisionIcon { get; set; }
        public DateTime MissionVisionCreatedAt { get; set; } = DateTime.Now;
    }
}
