using Microsoft.AspNetCore.Components;

namespace Renovation.UI.Controls.Datagrid
{
    public partial class DataGrid<TItem> : ComponentBase
    {
        [Parameter]
        public IEnumerable<TItem> Items { get; set; }

        internal readonly List<DataGridColumn<TItem>> Columns = [];

        [Parameter]
        public RenderFragment ChildContent { get; set; }

        [Parameter]
        public Func<TItem, string?>? RowClass { get; set; }

        //use lamba expression to conditionalise which row is clickable.
        [Parameter]
        public Func<TItem, bool>? IsRowClickable { get; set; }

        [Parameter]
        public EventCallback<TItem> RowClicked { get; set; }

        internal void AddColumn(DataGridColumn<TItem> column)
        {
            Columns.Add(column);
            StateHasChanged();
        }

        //Sorting takes place in the dataGrid. 
        internal void SortBy(DataGridColumn<TItem> column) 
        { 
            if(!column.Sortable)
                return;



        }

        private async Task HandleRowClick(TItem item, bool canClick) 
        { 
            if(canClick)
            {
                await RowClicked.InvokeAsync(item);
            }
        }


    }
}
