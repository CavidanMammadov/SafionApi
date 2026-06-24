using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Entities
{
    public class Difficulty
    {
        public int DifficultyId { get; set; }
        public int DifficultySector { get; set; }
        public string DifficultyTitle { get; set; }
        public string DifficultyDescription { get; set; }
        public string DifficultyIcon { get; set; }
        public DateTime DifficultyCreatedAt { get; set; } = DateTime.Now;
    }
}
