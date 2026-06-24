using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Package
    {
        public int PackageId { get; set; }
        public DateTime PackageCreatedAt { get; set; } = DateTime.Now;

        public ICollection<PackageOption> Options { get; set; }
    }
}
