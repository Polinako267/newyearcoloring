using NewYearColoring.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Application.Palette
{
    public class PaletteService
    {
        private readonly List<NamedColor> _recent = new();
        public NamedColor Current { get; private set; } = NamedColors.All[0];
        public IReadOnlyList<NamedColor> Recent => _recent;
        public IReadOnlyList<NamedColor> All => NamedColors.All;           
        public void SetColor(NamedColor color)                             
        {
            Current = color;
            _recent.Remove(color);
            _recent.Insert(0, color);
            if (_recent.Count > 8) _recent.RemoveAt(8);                    
        }
        public NamedColor RandomColor()                                    
        {
            var c = NamedColors.All[Random.Shared.Next(NamedColors.All.Length)];
            SetColor(c);
            return c;
        }
    }
}
