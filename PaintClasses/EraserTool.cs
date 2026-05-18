using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PaintClasses
{
    public class EraserTool : Tools
    {
        private Canvas canvas;
        private double eraserRadius;

        public EraserTool(Canvas canvas, double eraserSize) 
        {
            this.canvas = canvas;
            this.eraserRadius = eraserSize / 2;
        }

        public override void OnMouseDown(Point pos)
        {
            EraseAtPosition(pos);
        }

        public override void OnMouseMove(Point pos)
        {
            EraseAtPosition(pos);
        }

        public override void OnMouseUp(Point pos)
        {

        }

        private void EraseAtPosition(Point pos)
        {
            var toRemove = new List<UIElement>();

            foreach (UIElement element in canvas.Children)
            {
                if (element is Shape shape)
                {
                    Point center = GetShapeCenter(shape);

                    double dx = center.X - pos.X;
                    double dy = center.Y - pos.Y;
                    double distance = Math.Sqrt(dx * dx + dy * dy);

                    if (distance <= eraserRadius)
                    {
                        toRemove.Add(shape);
                    }
                }
            }

            foreach (var el in toRemove)
            {
                canvas.Children.Remove(el);
            }
        }

        private Point GetShapeCenter(Shape shape)
        {
            if (shape is Line line)
            {
                return new Point((line.X1 + line.X2) / 2, (line.Y1 + line.Y2) / 2);
            }

            double left = Canvas.GetLeft(shape);
            double top = Canvas.GetTop(shape);

            if (double.IsNaN(left)) left = 0;
            if (double.IsNaN(top)) top = 0;

            return new Point(left + shape.Width / 2, top + shape.Height / 2);
        }
    }
}
