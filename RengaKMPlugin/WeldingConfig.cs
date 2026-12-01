using System;

namespace RengaKMPlugin
{
    public enum WeldType
    {
        Mounting,
        Factory
    }

    public class WeldingConfig
    {
        public WeldType Type { get; set; } = WeldType.Mounting;

        public double Step { get; set; } = 50.0;
        public double TickLength { get; set; } = 15.0;
        public double AngleDeg { get; set; } = 60.0;
        public int Scale { get; set; } = 100;
        public int Side { get; set; } = 1;
        public bool TicksAtEnds { get; set; } = true;
        public bool DrawBaseLine { get; set; } = true;

        // Базовое значение смещения теперь 10 мм
        public double EndTickOffset { get; set; } = 10.0;

        public bool AutoReplaceOnDraw { get; set; } = false;
    }
}