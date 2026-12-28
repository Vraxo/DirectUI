using System.Numerics;
using DirectUI;
using DirectUI.Drawing;
using DirectUI.Styling;
using Bankan.Core;

namespace Bankan.Board;

public class ColumnRenderer
{
    private readonly TaskRenderer _taskRenderer;
    private readonly DragDropHandler _dragDropHandler;
    private readonly ModalManager _modalManager;

    public ColumnRenderer(TaskRenderer taskRenderer, DragDropHandler dragDropHandler, ModalManager modalManager)
    {
        _taskRenderer = taskRenderer;
        _dragDropHandler = dragDropHandler;
        _modalManager = modalManager;
    }

    private void DrawColumnInterior(KanbanColumn column, float innerContentLogicalWidth)
    {
        DrawColumnHeader(column, innerContentLogicalWidth);
        DrawColumnTasks(column, innerContentLogicalWidth);
        DrawAddTaskButton(column, innerContentLogicalWidth);
    }

    public void DrawColumnContent(KanbanColumn column, float logicalColumnWidth)
    {
        var contentPadding = 15f;
        var gap = 10f;

        BoxStyle columnStyle = new()
        {
            FillColor = new Color(30, 30, 30, 255),
            Roundness = 0.1f,
            BorderLength = 0
        };

        var columnBounds = UI.AutoPanel(
            id: column.Id,
            logicalWidth: logicalColumnWidth,
            drawContent: (innerWidth) => DrawColumnInterior(column, innerWidth),
            style: columnStyle,
            padding: new Vector2(contentPadding, contentPadding),
            gap: gap
        );

        int finalTaskIndex = column.Tasks.Count;
        _dragDropHandler.UpdateDropTargetForColumn(column, columnBounds, finalTaskIndex);
    }

    private static void DrawColumnHeader(KanbanColumn column, float innerContentLogicalWidth)
    {
        ButtonStyle titleStyle = new()
        {
            FontColor = new(224, 224, 224, 255),
            FontSize = 18,
            FontWeight = Vortice.DirectWrite.FontWeight.SemiBold
        };

        UI.Text(
            column.Id + "_title",
            column.Title,
            new(innerContentLogicalWidth, 30),
            titleStyle,
            new(HAlignment.Center, VAlignment.Center));

        UI.Separator(
            innerContentLogicalWidth,
            2,
            5,
            new(51, 51, 51, 255));
    }

    private void DrawColumnTasks(KanbanColumn column, float innerContentLogicalWidth)
    {
        int currentTaskIndex = 0;

        foreach (Task task in column.Tasks)
        {
            _taskRenderer.DrawDropIndicator(column, currentTaskIndex, innerContentLogicalWidth);

            if (task != _dragDropHandler.DraggedTask)
            {
                _taskRenderer.DrawTaskWidget(column, task, currentTaskIndex, innerContentLogicalWidth);
            }
            else
            {
                TaskRenderer.DrawDragPlaceholder(task, innerContentLogicalWidth);
            }

            currentTaskIndex++;
        }

        _taskRenderer.DrawDropIndicator(column, currentTaskIndex, innerContentLogicalWidth);
    }

    private void DrawAddTaskButton(KanbanColumn column, float innerContentLogicalWidth)
    {
        if (column.Id != "todo")
        {
            return;
        }


        var addTaskTheme = StyleManager.Get<ButtonStylePack>("addTaskButton");




        if (UI.Button(
            id: column.Id + "_add_task",
            text: "+ Add Task",
            size: new(innerContentLogicalWidth, 40),
            theme: addTaskTheme))
        {
            _modalManager.OpenAddTaskModal(column);
        }
    }
}