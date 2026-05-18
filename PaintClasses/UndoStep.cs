using PaintClasses;

public class UndoStep
{
    private Stack<DrawingState> undoStack = new Stack<DrawingState>();

    public void SaveState(DrawingState state)
    {
        DrawingState copy = new DrawingState
        {
            Elements = new List<System.Windows.UIElement>(state.Elements),
            Background = state.Background
        };
        undoStack.Push(copy);
    }

    public DrawingState Undo()
    {
        if (undoStack.Count > 1)
        {
            undoStack.Pop();
            return undoStack.Peek();
        }
        return null;
    }

    public bool CanUndo => undoStack.Count > 1;
}
