public class ScreenColorPicker : IScreenColorPicker
{
    public System.Windows.Media.Color GetColorAt(System.Windows.Point screenPoint)
    {
        using (var bmp = new Bitmap(1, 1))
        {
            using (var g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen((int)screenPoint.X, (int)screenPoint.Y, 0, 0, new System.Drawing.Size(1, 1));
            }

            var color = bmp.GetPixel(0, 0);
            return System.Windows.Media.Color.FromRgb(color.R, color.G, color.B);
        }
    }
}