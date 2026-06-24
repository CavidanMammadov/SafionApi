using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Problem
    {
        public int ProblemId { get; set; }
        public string ProblemTitle { get; set; }
        public string ProblemDescription { get; set; }
        public string ProblemIcon { get; set; }
        public DateTime ProblemCreatedAt { get; set; } = DateTime.Now;
    }
}
