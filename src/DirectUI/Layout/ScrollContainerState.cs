using System.Numerics;

namespace DirectUI;

public class ScrollContainerState : ILayoutContainer
{
    internal Vector2 CurrentScrollOffset { get; set; }
    internal Vector2 Padding { get; set; }

    internal int Id { get; set; }
    internal Vector2 Position { get; set; }
    internal Vector2 VisibleSize { get; set; }
    internal Vector2 ContentSize { get; set; }
    internal bool IsHovered { get; set; }

    internal Vector2 CalculatedContentSize { get; set; }
    private Vector2 ContentStartPosition { get; set; }

    public ScrollContainerState() { }

    public Vector2 GetCurrentPosition() => ContentStartPosition;

    public void Advance(Vector2 elementSize)
    {
        CalculatedContentSize = Vector2.Max(CalculatedContentSize, elementSize);
    }

    internal void SetContentStartPosition(Vector2 position)
    {
        ContentStartPosition = position;
    }
}