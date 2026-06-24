using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class ContactInfo
    {
        public int ContactInfoId { get; set; }
        public string ContactInfoEmail { get; set; }
        public string ContactInfoPhone { get; set; }
        public string ContactInfoAddress { get; set; }
        public DateTime ContactInfoCreatedAt { get; set; } = DateTime.Now;

        public ICollection<SocialMedia> SocialMedias { get; set; }
    }
}
