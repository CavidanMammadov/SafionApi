using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Solution
    {
        public int SolutionId { get; set; }
        public int SolutionSector { get; set; }
        public string SolutionTitle { get; set; }
        public string SolutionDescription { get; set; }
        public string SolutionIcon { get; set; }
        public DateTime SolutionCreatedAt { get; set; } = DateTime.Now;
    }
}
