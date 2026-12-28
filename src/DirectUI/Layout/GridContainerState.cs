using System.Numerics;

namespace DirectUI;

public class GridContainerState : ILayoutContainer
{
    internal int Id { get; }
    public Vector2 StartPosition { get; }
    internal int NumColumns { get; }
    public Vector2 Gap { get; }
    public Vector2 AvailableSize { get; }

    public float CellWidth { get; }
    internal List<float> RowHeights { get; } = new();
    internal float CurrentRowMaxHeight { get; set; } = 0f;
    internal int CurrentCellIndex { get; set; } = 0;
    internal Vector2 CurrentDrawPosition { get; set; }

    internal float AccumulatedWidth { get; set; } = 0f;
    internal float AccumulatedHeight { get; set; } = 0f;


    public GridContainerState(int id, Vector2 startPosition, Vector2 availableSize, int numColumns, Vector2 gap)
    {
        Id = id;
        StartPosition = startPosition;
        AvailableSize = availableSize;
        NumColumns = Math.Max(1, numColumns);
        Gap = gap;

        float totalHorizontalGap = Math.Max(0, NumColumns - 1) * Gap.X;
        float widthForCells = AvailableSize.X - totalHorizontalGap;
        CellWidth = (NumColumns > 0) ? Math.Max(0, widthForCells / NumColumns) : 0;

        CurrentDrawPosition = startPosition;
        RowHeights.Add(0);
    }

    internal void MoveToNextCell(Vector2 elementSize)
    {
        CurrentRowMaxHeight = Math.Max(CurrentRowMaxHeight, elementSize.Y);

        int currentCol = CurrentCellIndex % NumColumns;
        float currentWidth = (currentCol + 1) * CellWidth + currentCol * Gap.X;
        AccumulatedWidth = Math.Max(AccumulatedWidth, currentWidth);


        CurrentCellIndex++;
        int nextCol = CurrentCellIndex % NumColumns;

        if (nextCol == 0)
        {
            RowHeights[^1] = CurrentRowMaxHeight;
            AccumulatedHeight += CurrentRowMaxHeight + (RowHeights.Count > 1 ? Gap.Y : 0);

            CurrentRowMaxHeight = 0f;
            RowHeights.Add(0);

            float newY = StartPosition.Y;
            for (int i = 0; i < RowHeights.Count - 1; i++)
            {
                newY += RowHeights[i] + Gap.Y;
            }

            CurrentDrawPosition = new Vector2(StartPosition.X, newY);

        }
        else
        {
            float currentX = StartPosition.X + nextCol * (CellWidth + Gap.X);
            CurrentDrawPosition = new Vector2(currentX, CurrentDrawPosition.Y);
        }
    }

    internal Vector2 GetTotalOccupiedSize()
    {
        float finalHeight = AccumulatedHeight + CurrentRowMaxHeight;
        return new Vector2(AccumulatedWidth, finalHeight);
    }

    public Vector2 GetCurrentPosition() => CurrentDrawPosition;

    public void Advance(Vector2 elementSize) => MoveToNextCell(elementSize);
}