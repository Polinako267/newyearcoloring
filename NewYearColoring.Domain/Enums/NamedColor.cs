using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Enums
{
    public record NamedColor(string Name, byte R, byte G, byte B)
    {
        public string Hex => $"#{R:X2}{G:X2}{B:X2}";
    }

    public static class NamedColors
    {
        public static readonly NamedColor[] All =
        {
            new("Красный",     220, 30, 30),
            new("Оранжевый",   240, 140, 30),
            new("Жёлтый",      250, 220, 40),
            new("Зелёный",     40, 180, 70),
            new("Голубой",     70, 170, 230),
            new("Синий",       40, 70, 200),
            new("Фиолетовый",  140, 60, 180),
            new("Розовый",     250, 140, 180),
            new("Коричневый",  140, 90, 50),
            new("Белый",       255, 255, 255),
            new("Чёрный",      20, 20, 20),
            new("Серый",       150, 150, 150),
            new("Бирюзовый",   40, 200, 200),
            new("Салатовый",   150, 220, 60),
            new("Золотой",     220, 180, 30),
            new("Серебряный",  190, 190, 200)
        };
    }
}
