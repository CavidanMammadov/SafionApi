using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Application
    {

        public int ApplicationId { get; set; }
        public string ApplicationFullName { get; set; }
        public string ApplicationPosition { get; set; }
        public string ApplicationCompanyName { get; set; }
        public string ApplicationEmail { get; set; }
        public string ApplicationPhone { get; set; }
        public string ApplicationSector { get; set; }
        public string ApplicationEmployeeCount { get; set; }
        public int? ApplicationFacilityCount { get; set; }
        public int? ApplicationRequestedFacilityCount { get; set; }
        public string ApplicationDescription { get; set; }
        public string ApplicationFilePath { get; set; }
        public DateTime ApplicationStartDate { get; set; }
        public DateTime ApplicationCreatedAt { get; set; } = DateTime.Now;
        public ICollection<ApplicationInterestedService> InterestedServices { get; set; }
    }
}
