using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class RiskFactor
    {
        public int RiskFactorId { get; set; }
        public string RiskFactorFactors { get; set; }
        public DateTime RiskFactorCreatedAt { get; set; } = DateTime.Now;
    }
}
