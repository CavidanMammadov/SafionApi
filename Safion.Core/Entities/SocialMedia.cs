using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class SocialMedia
    {
        public int SocialMediaId { get; set; }
        public int SocialMediaContactInfoId { get; set; }
        public ContactInfo ContactInfo { get; set; }
        public int SocialMediaPlatform { get; set; }
        public string SocialMediaUrl { get; set; }
        public DateTime SocialMediaCreatedAt { get; set; } = DateTime.Now;
    }
}
