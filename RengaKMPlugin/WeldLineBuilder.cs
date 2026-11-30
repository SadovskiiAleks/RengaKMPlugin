using System;
using System.Collections.Generic;

namespace RengaKMPlugin
{
    public struct Pt2 { public double X, Y; public Pt2(double x, double y) { X = x; Y = y; } }
    public struct Seg2 { public Pt2 A, B; public Seg2(Pt2 a, Pt2 b) { A = a; B = b; } }

    public static class WeldLineBuilder
    {
        public static List<Seg2> BuildTicks(Pt2 p1, Pt2 p2, WeldingConfig cfg)
        {
            var result = new List<Seg2>();
            if (cfg.Step <= 0 || cfg.TickLength <= 0) return result;

            double scaleFactor = 1.0 / cfg.Scale;
            double stepModel = cfg.Step * scaleFactor;
            double tickLengthModel = cfg.TickLength * scaleFactor;

            double dx = p2.X - p1.X;
            double dy = p2.Y - p1.Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 1e-9) return result;

            double ux = dx / len, uy = dy / len;
            double nx = -uy, ny = ux; // Нормаль

            // 1. Формируем сетку позиций
            var rawPositions = new List<double>();
            if (cfg.TicksAtEnds)
            {
                rawPositions.Add(0);
                rawPositions.Add(len);
            }
            for (double s = stepModel; s < len - 1e-6; s += stepModel)
            {
                rawPositions.Add(s);
            }

            // 2. Фильтруем позиции, чтобы избежать наложений на концах линии
            var positions = new List<double>();
            foreach (var p in rawPositions)
            {
                if (p > 1e-6 && p < tickLengthModel) continue;
                if (p < len - 1e-6 && (len - p) < tickLengthModel) continue;
                positions.Add(p);
            }

            double angleRad = cfg.AngleDeg * Math.PI / 180.0;

            foreach (double s in positions)
            {
                Pt2 basePt = new Pt2(p1.X + ux * s, p1.Y + uy * s);

                if (cfg.Type == WeldType.Mounting)
                {
                    // Монтажный шов (одна засечка, точно от линии)
                    double tx = nx * Math.Sin(angleRad) + ux * Math.Cos(angleRad);
                    double ty = ny * Math.Sin(angleRad) + uy * Math.Cos(angleRad);
                    result.Add(MakeTick(basePt, tx * cfg.Side, ty * cfg.Side, tickLengthModel));
                }
                else
                {
                    // Заводской шов (крест "Х", нижние вершины которого лежат ровно на линии)
                    double sin45 = Math.Sin(Math.PI / 4);
                    double cos45 = Math.Cos(Math.PI / 4);

                    double n_x = nx * cfg.Side;
                    double n_y = ny * cfg.Side;

                    // Нижние точки креста (лежат ровно на линии)
                    Pt2 bl = new Pt2(basePt.X - ux * (tickLengthModel / 2) * sin45, basePt.Y - uy * (tickLengthModel / 2) * sin45);
                    Pt2 br = new Pt2(basePt.X + ux * (tickLengthModel / 2) * sin45, basePt.Y + uy * (tickLengthModel / 2) * sin45);

                    // Верхние точки креста
                    Pt2 tr = new Pt2(basePt.X + n_x * tickLengthModel * cos45 + ux * (tickLengthModel / 2) * sin45,
                                     basePt.Y + n_y * tickLengthModel * cos45 + uy * (tickLengthModel / 2) * sin45);
                    Pt2 tl = new Pt2(basePt.X + n_x * tickLengthModel * cos45 - ux * (tickLengthModel / 2) * sin45,
                                     basePt.Y + n_y * tickLengthModel * cos45 - uy * (tickLengthModel / 2) * sin45);

                    result.Add(new Seg2(bl, tr));
                    result.Add(new Seg2(br, tl));
                }
            }
            return result;
        }

        private static Seg2 MakeTick(Pt2 basePt, double tx, double ty, double length)
        {
            return new Seg2(basePt, new Pt2(basePt.X + tx * length, basePt.Y + ty * length));
        }
    }
}