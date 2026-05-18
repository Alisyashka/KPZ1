public class EyedropperTool : Tools
{
    private readonly IScreenColorPicker colorPicker;
    private readonly Action<System.Windows.Media.Color> onColorPicked;

    public EyedropperTool(IScreenColorPicker colorPicker, Action<System.Windows.Media.Color> onColorPicked)
    {
        this.colorPicker = colorPicker;
        this.onColorPicked = onColorPicked;
    }

    public override void OnMouseDown(Point pos)
    {
        var screenPos = GetMouseScreenPosition();
        var color = colorPicker.GetColorAt(screenPos);
        onColorPicked?.Invoke(color);
    }

    public override void OnMouseMove(Point pos) { }
    public override void OnMouseUp(Point pos) { }

    private Point GetMouseScreenPosition()
    {
        var position = System.Windows.Input.Mouse.GetPosition(Application.Current.MainWindow);
        var source = PresentationSource.FromVisual(Application.Current.MainWindow);

        if (source?.CompositionTarget == null)
            return new Point();

        var transform = source.CompositionTarget.TransformToDevice;
        var dpiPoint = transform.Transform(position);
        var windowPos = Application.Current.MainWindow.PointToScreen(new Point(0, 0));

        return new Point(windowPos.X + dpiPoint.X, windowPos.Y + dpiPoint.Y);
    }
}