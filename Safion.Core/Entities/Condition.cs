using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Condition
    {
        public int ConditionId { get; set; }
        public string ConditionDuration { get; set; }
        public string ConditionWorkingHours { get; set; }
        public string ConditionWorkingDays { get; set; }
        public string ConditionEmail { get; set; }
        public DateTime ConditionCreatedAt { get; set; } = DateTime.Now;
    }
}
