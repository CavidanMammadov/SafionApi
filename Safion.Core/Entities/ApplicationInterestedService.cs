using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class ApplicationInterestedService
    {
        public int ApplicationInterestedServiceId { get; set; }
        public int ApplicationInterestedServiceApplicationId { get; set; }
        public Application Application { get; set; }
        public string ApplicationInterestedServiceServiceName { get; set; }
        public DateTime ApplicationInterestedServiceCreatedAt { get; set; } = DateTime.Now;
    }
}
