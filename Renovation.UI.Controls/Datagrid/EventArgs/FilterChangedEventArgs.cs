using System.Linq.Expressions;

namespace Renovation.UI.Controls.Datagrid.EventArgs
{
    public class FilterChangedEventArgs<TItem>
    {
        public string propertyName { get; set; }

        public Enum? SelectedEnum { get;set; }

        public string label { get; set; }       
        
        public Expression<Func<TItem, bool>> Expression { get; set; }
    }
}
