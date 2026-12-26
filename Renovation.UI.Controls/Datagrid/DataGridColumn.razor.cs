using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Renovation.UI.Controls.Datagrid
{
    public partial class DataGridColumn<TItem> : ComponentBase
    {
        [CascadingParameter]
        public DataGrid<TItem> Owner { get; set; }

        [Parameter]
        public string Title { get; set; }

        [Parameter]
        public Func<TItem, object> Field { get; set; }

        [Parameter] public bool Sortable { get; set; } = true;

        //render fragment is a chunk of UI. 
        [Parameter] public RenderFragment<TItem> Template { get; set; }

        internal bool SortDescending { get; set; } = false;

        //build the expression tree here then execute it on the method. 
        [Parameter]
        public Expression<Func<TItem, object>>? SortBy { get; set; }

        //add expressions for other sorts of filters. 
        [Parameter]
        public Expression<Func<TItem, bool>>? FilterBy { get; set; }

        protected override void OnInitialized()
        {
            Owner.AddColumn(this);
        }
    }
}
