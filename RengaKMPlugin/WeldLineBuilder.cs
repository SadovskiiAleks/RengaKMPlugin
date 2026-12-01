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
            double offsetModel = cfg.EndTickOffset * scaleFactor;

            double dx = p2.X - p1.X;
            double dy = p2.Y - p1.Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 1e-9) return result;

            double ux = dx / len, uy = dy / len;
            double nx = -uy, ny = ux;

            // Вычисляем половину ширины креста (только для заводского шва)
            double crossHalfWidth = (cfg.Type == WeldType.Factory)
                ? (tickLengthModel * Math.Sin(Math.PI / 4) / 2)
                : 0;

            var positions = new List<double>();
            double startPos = cfg.TicksAtEnds ? offsetModel : stepModel;
            double endPos = len - offsetModel;

            // Первая засечка
            if (cfg.TicksAtEnds && startPos >= crossHalfWidth && startPos <= len - crossHalfWidth)
                positions.Add(startPos);

            // Последняя засечка
            if (cfg.TicksAtEnds && endPos >= crossHalfWidth && endPos <= len - crossHalfWidth && Math.Abs(endPos - startPos) > 1e-6)
                positions.Add(endPos);

            // Промежуточные засечки
            for (double s = stepModel; s < len - 1e-6; s += stepModel)
            {
                if (s < crossHalfWidth || s > len - crossHalfWidth) continue;
                if (cfg.TicksAtEnds && (Math.Abs(s - startPos) < 1e-6 || Math.Abs(s - endPos) < 1e-6)) continue;
                positions.Add(s);
            }

            // Сортируем и фильтруем наложения (если расстояние меньше ширины креста - удаляем)
            positions.Sort();
            var finalPositions = new List<double>();
            double minDistance = (cfg.Type == WeldType.Factory)
                ? (tickLengthModel * Math.Sin(Math.PI / 4))
                : (tickLengthModel * 0.1);

            foreach (var p in positions)
            {
                if (finalPositions.Count == 0 || (p - finalPositions[finalPositions.Count - 1]) >= minDistance)
                    finalPositions.Add(p);
            }

            double angleRad = cfg.AngleDeg * Math.PI / 180.0;

            foreach (double s in finalPositions)
            {
                Pt2 basePt = new Pt2(p1.X + ux * s, p1.Y + uy * s);

                if (cfg.Type == WeldType.Mounting)
                {
                    double tx = nx * Math.Sin(angleRad) + ux * Math.Cos(angleRad);
                    double ty = ny * Math.Sin(angleRad) + uy * Math.Cos(angleRad);
                    result.Add(MakeTick(basePt, tx * cfg.Side, ty * cfg.Side, tickLengthModel));
                }
                else
                {
                    double sin45 = Math.Sin(Math.PI / 4);
                    double cos45 = Math.Cos(Math.PI / 4);

                    double n_x = nx * cfg.Side;
                    double n_y = ny * cfg.Side;

                    Pt2 bl = new Pt2(basePt.X - ux * (tickLengthModel / 2) * sin45, basePt.Y - uy * (tickLengthModel / 2) * sin45);
                    Pt2 br = new Pt2(basePt.X + ux * (tickLengthModel / 2) * sin45, basePt.Y + uy * (tickLengthModel / 2) * sin45);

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