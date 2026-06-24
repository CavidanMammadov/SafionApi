using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Result
    {
        public int ResultId { get; set; }
        public string ResultDescription { get; set; }
        public DateTime ResultCreatedAt { get; set; } = DateTime.Now;
    }
}
