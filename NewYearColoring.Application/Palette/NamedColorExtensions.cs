using NewYearColoring.Domain.Enums;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Application.Palette
{
    public static class NamedColorExtensions
    {
        public static SKColor ToSk(this NamedColor c) => new SKColor(c.R, c.G, c.B);
    }
}
