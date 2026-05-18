using System.Windows;

namespace PaintClasses
{
    public abstract class Tools
    {
        public abstract void OnMouseDown(Point pos);
        public abstract void OnMouseMove(Point pos);
        public abstract void OnMouseUp(Point pos);
    }

}
