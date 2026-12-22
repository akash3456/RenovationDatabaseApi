using Microsoft.AspNetCore.Components;
using System.Collections;
using System.Linq;
using System.Linq.Expressions;

namespace Renovation.UI.Controls.Datagrid
{
    public partial class DataGrid<TItem> : ComponentBase
    {
        [Parameter]
        public IEnumerable<TItem> Items { get; set; }

        private IEnumerable<TItem> SortedItems { get; set; }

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

        protected override void OnParametersSet()
        {
            SortedItems = Items;
        }

        //Sorting takes place in the dataGrid. 
        internal void SortBy(DataGridColumn<TItem> column)
        {
            if (!column.Sortable)
                return;

            if (column.SortDescending)
            {
                column.SortDescending = false;
                var compileExpr = column.SortBy?.Compile();
                SortedItems = Items.OrderByDescending(compileExpr!);
            }
            else
            {
                if (column.SortBy != null)
                {
                    var expr = column.SortBy?.Compile();
                    SortedItems = Items.OrderBy(expr!);
                    column.SortDescending = true;
                }
            }
            //you have to invoke the compile method to execute the code on the expression which is sortBy

        }

        private async Task HandleRowClick(TItem item, bool canClick)
        {
            if (canClick)
            {
                await RowClicked.InvokeAsync(item);
            }
        }


    }
}
