using System;
using System.Drawing;
using System.Windows;
using System.Windows.Media;
using System.Windows.Interop;

namespace PaintClasses
{
    public class EyedropperTool : Tools
    {
        private readonly Action<System.Windows.Media.Color> onColorPicked;

        public EyedropperTool(Action<System.Windows.Media.Color> onColorPicked)
        {
            this.onColorPicked = onColorPicked;
        }

        public override void OnMouseDown(System.Windows.Point pos)
        {
            System.Windows.Point mousePos = GetMouseScreenPosition();

            using (var bmp = new Bitmap(1, 1))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen((int)mousePos.X, (int)mousePos.Y, 0, 0, new System.Drawing.Size(1, 1));
                }

                System.Drawing.Color color = bmp.GetPixel(0, 0);
                System.Windows.Media.Color wpfColor = System.Windows.Media.Color.FromRgb(color.R, color.G, color.B);
                onColorPicked?.Invoke(wpfColor);
            }
        }

        public override void OnMouseMove(System.Windows.Point pos)
        {
        }

        public override void OnMouseUp(System.Windows.Point pos)
        {
        }

        private System.Windows.Point GetMouseScreenPosition()
        {
            var position = System.Windows.Input.Mouse.GetPosition(Application.Current.MainWindow);

            var source = PresentationSource.FromVisual(Application.Current.MainWindow);
            if (source?.CompositionTarget == null)
                return new System.Windows.Point();

            var transform = source.CompositionTarget.TransformToDevice;
            var dpiPoint = transform.Transform(position);

            var windowPos = Application.Current.MainWindow.PointToScreen(new System.Windows.Point(0, 0));

            return new System.Windows.Point(windowPos.X + dpiPoint.X, windowPos.Y + dpiPoint.Y);
        }
    }
}
