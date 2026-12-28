namespace DirectUI;

public class DataGridColumn
{
    public string HeaderText { get; }

    public float InitialWidth { get; }

    public string DataPropertyName { get; }

    public DataGridColumn(string headerText, float initialWidth, string dataPropertyName)
    {
        HeaderText = headerText;
        InitialWidth = initialWidth;
        DataPropertyName = dataPropertyName;
    }
}