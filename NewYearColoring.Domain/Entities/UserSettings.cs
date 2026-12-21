using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Entities
{
    public class UserSettings
    {
        public int UserId { get; set; }              
        public bool SoundEnabled { get; set; } = true;
        public bool MusicEnabled { get; set; } = true;
        public int MusicVolume { get; set; } = 50;
        public bool DarkTheme { get; set; } = false;
        public int DefaultBrushSize { get; set; } = 5;
        public bool HintsEnabled { get; set; } = true;
        public string? LastMode { get; set; }
    }
}
