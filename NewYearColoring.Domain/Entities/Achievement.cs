using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Entities
{
    public class Achievement
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;   
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
