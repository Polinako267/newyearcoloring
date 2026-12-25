using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Entities
{
    public class UserStatistics
    {
        public int UserId { get; set; }
        public int ColoringsCompleted { get; set; }
        public int DrawingsCreated { get; set; }
        public int DecemberColorings { get; set; }
        public int DecemberDrawings { get; set; }
    }
}
