using Renga;
using System;
using System.Collections.Generic;

namespace RengaKMPlugin
{
    public static class WeldLineReplacer
    {
        public static bool Replace(IApplication app, WeldingConfig cfg)
        {
            if (app.ActiveView?.Type != ViewType.ViewType_Drawing) return false;

            var modelView = app.ActiveView as IModelView;
            if (modelView == null) return false;

            var drawingModel = app.Project.Drawings2.GetById(modelView.RepresentedEntityId) as IModel;
            if (drawingModel == null) return false;

            Array selRaw = app.Selection.GetSelectedObjects();
            if (selRaw == null || selRaw.Length == 0) return false;

            var op = app.Project.CreateOperationWithUndo(drawingModel.Id);
            op.Start();
            try
            {
                foreach (object o in selRaw)
                {
                    int id = Convert.ToInt32(o);
                    var obj = drawingModel.GetObjects().GetById(id);
                    if (obj == null) continue;

                    var segs = ExtractSegments(obj);
                    if (segs == null || segs.Count == 0) continue;

                    // Удаляем исходный объект (линию)
                    drawingModel.DeleteObjectById(id);

                    foreach (var seg in segs)
                    {
                        // Отрисовываем базовую линию, только если это разрешено настройками
                        if (cfg.DrawBaseLine)
                        {
                            CreateLine(drawingModel, app, seg.A, seg.B);
                        }

                        // Строим и отрисовываем засечки
                        var ticks = WeldLineBuilder.BuildTicks(seg.A, seg.B, cfg);
                        foreach (var t in ticks)
                            CreateLine(drawingModel, app, t.A, t.B);
                    }
                }
                op.Apply();
                return true;
            }
            catch
            {
                op.Rollback();
                throw;
            }
        }

        private static List<Seg2> ExtractSegments(object obj)
        {
            var result = new List<Seg2>();

            if (obj is ICurve2D curve)
            {
                result.Add(new Seg2(ToPt(curve.GetBeginPoint()), ToPt(curve.GetEndPoint())));
                return result;
            }

            if (obj is IPolyCurve2D poly)
            {
                for (int i = 0; i < poly.GetSegmentCount(); i++)
                {
                    var s = poly.GetSegment(i);
                    if (s is ICurve2D c2)
                        result.Add(new Seg2(ToPt(c2.GetBeginPoint()), ToPt(c2.GetEndPoint())));
                }
                return result;
            }

            if (obj is IBaseline2DObject baseObj)
            {
                var bl = baseObj.GetBaseline();
                if (bl != null) return ExtractSegments(bl);
            }

            return result;
        }

        private static Pt2 ToPt(Point2D p) => new Pt2(p.X, p.Y);

        private static void CreateLine(IModel model, IApplication app, Pt2 a, Pt2 b)
        {
            var args = model.CreateNewEntityArgs();
            args.TypeId = EntityTypes.DrawingLine;

            var placement = new Placement2D
            {
                Origin = new Point2D { X = 0, Y = 0 },
                xAxis = new Vector2D { X = 1, Y = 0 }
            };
            args.Placement2D = placement;

            var lineObj = model.CreateObject(args);
            if (lineObj is IBaseline2DObject baseObj)
            {
                var seg = app.Math.CreateLineSegment2D(
                    new Point2D { X = a.X, Y = a.Y },
                    new Point2D { X = b.X, Y = b.Y });
                baseObj.SetBaseline(seg);
            }
        }
    }
}