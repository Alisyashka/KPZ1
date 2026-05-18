using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PaintClasses
{
    public class BrushTool :Tools
    {
        private Canvas canvas;
        private bool isDrawing;
        private Point previousPoint;
        private Brush brush;
        private double thickness;

        public BrushTool(Canvas canvas, Brush brush, double thickness = 5)
        {
            this.canvas = canvas;
            this.brush = brush;
            this.thickness = thickness;
        }

        public override void OnMouseDown(Point pos)
        {
            isDrawing = true;
            previousPoint = pos;
        }

        public override void OnMouseMove(Point pos)
        {
            if (isDrawing)
            {
                Line line = new Line
                {
                    Stroke = brush,
                    StrokeThickness = thickness,
                    X1 = previousPoint.X,
                    Y1 = previousPoint.Y,
                    X2 = pos.X,
                    Y2 = pos.Y,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round
                };

                canvas.Children.Add(line);
                previousPoint = pos;
            }
        }

        public override void OnMouseUp(Point pos)
        {
            isDrawing = false;
        }
    }
}
