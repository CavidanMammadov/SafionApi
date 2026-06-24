using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class PackageOption
    {
        public int PackageOptionId { get; set; }
        public int PackageOptionPackageId { get; set; }
        public Package Package { get; set; }
        public int PackageOptionSectionId { get; set; }
        public string PackageOptionDataString { get; set; }
        public DateTime PackageOptionCreatedAt { get; set; } = DateTime.Now;
    }
}
