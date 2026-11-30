using System;

namespace RengaKMPlugin
{
    public enum WeldType
    {
        Mounting,   // монтажный
        Factory     // заводской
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

        /// <summary>Оставлять ли базовую линию шва (если false - останутся только засечки)</summary>
        public bool DrawBaseLine { get; set; } = true;
    }
}