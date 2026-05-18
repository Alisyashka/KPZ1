using System.Windows;
using System.Windows.Media;

namespace PaintClasses
{
    public class DrawingState
    {
        public List<UIElement> Elements = new List<UIElement>();
        public Brush Background { get; set; }
    }
}
