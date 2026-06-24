using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Repositories
{
    public class ProgramApplyment
    {
        public int ProgramApplymentId { get; set; }
        public string ProgramApplymentApplyment { get; set; }
        public DateTime ProgramApplymentCreatedAt { get; set; } = DateTime.Now;
    }
}
