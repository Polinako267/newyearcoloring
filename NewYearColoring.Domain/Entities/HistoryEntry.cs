using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Entities
{
    public class HistoryEntry
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string EntryType { get; set; } = string.Empty;   
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
