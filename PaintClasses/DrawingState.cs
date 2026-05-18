public class DrawingState
{
    private readonly List<UIElement> elements = new();

    public IReadOnlyList<UIElement> Elements => elements;

    public Brush Background { get; set; }

    public void AddElement(UIElement element)
    {
        elements.Add(element);
    }

    public void RemoveElement(UIElement element)
    {
        elements.Remove(element);
    }
}