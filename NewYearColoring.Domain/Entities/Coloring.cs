using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Entities
{
    public class Coloring
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public ColoringCategory? Category { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Mood { get; set; }                
    }
}
