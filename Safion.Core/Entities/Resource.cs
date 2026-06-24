using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Resource
    {
        public int ResourceId { get; set; }
        public string ResourceCategory { get; set; }
        public string ResourceLegalActName { get; set; }
        public string ResourceUrl { get; set; }
        public DateTime ResourceCreatedAt { get; set; } = DateTime.Now;
    }
}
