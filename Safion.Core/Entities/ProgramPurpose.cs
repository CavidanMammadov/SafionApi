using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class ProgramPurpose
    {
        public int ProgramPurposeId { get; set; }
        public string ProgramPurposePurpose { get; set; }
        public DateTime ProgramPurposeCreatedAt { get; set; } = DateTime.Now;
    }
}
