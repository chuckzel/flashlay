using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace Flashlay.Core;

public interface ITableDefinition
{
    public void DefineColumns(TableColumnsDefinitionDescriptor columns);
    public float GetCellHeight();
}

public class RelativeGridDefinition : ITableDefinition
{
    public int GridColumns { get; set; }
    public int GridRows { get; set; }

    public void DefineColumns(TableColumnsDefinitionDescriptor columns)
    {
        for (int i = 0; i < GridColumns; i++)
        {
            columns.RelativeColumn();
        }
    }

    public float GetCellHeight()
    {
        return PageSizes.A4.Height / GridRows;
    }
}