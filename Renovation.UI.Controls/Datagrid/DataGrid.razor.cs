using Microsoft.AspNetCore.Components;
using Renovation.UI.Controls.Datagrid.Attributes;
using Renovation.UI.Controls.Datagrid.EventArgs;
using Renovation.UI.Controls.Datagrid.FilterHelpers;
using System.Collections;
using System.Linq;
using System.Linq.Expressions;

namespace Renovation.UI.Controls.Datagrid
{
    public partial class DataGrid<TItem> : ComponentBase
    {
        [Parameter]
        public IEnumerable<TItem> Items { get; set; }

        private IQueryable<TItem> SortedItems { get; set; }

        internal readonly List<DataGridColumn<TItem>> Columns = [];

        [Parameter]
        public RenderFragment ChildContent { get; set; }

        //put it in as a string so it can be used as in the html. 
        [Parameter]
        public Func<TItem, string?>? RowClass { get; set; }

        [Parameter]
        public FilterChangedEventArgs<TItem>? EventArgs { get; set; }

        //use lamba expression to conditionalise which row is clickable.
        //the lambda expression is the parameter.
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
            //this should pick up the parameter update.
            SortedItems = Items.AsQueryable();
            if (EventArgs != null)
            {
                ApplyFilter(EventArgs);
            }
        }

        internal void ApplyFilter(FilterChangedEventArgs<TItem> eventArgs)
        {
            //the blazor lifecycle handles the rest.

            if (eventArgs != null) 
            { 
                var getEnumMeta = eventArgs.SelectedEnum?.GetType();
                if (getEnumMeta?.Name == "CostFilters")
                {
                    var fieldInfo = getEnumMeta?.GetFields().Select(c => c.CustomAttributes);
                    //check for the enum operator here. 
                    foreach (var matchAttribute in fieldInfo)
                    {
                        var filterByAttribute = matchAttribute.Select(c => c.ConstructorArguments.FirstOrDefault(c => c.Value?.ToString() == eventArgs.label))?.FirstOrDefault().Value?.ToString();
                        if (filterByAttribute == eventArgs.label)
                        {
                            //write logic to bring back th filter attribute condition
                            var argument = matchAttribute.Select(c => c.ConstructorArguments).ToList()[1].FirstOrDefault();
                            //todo need to support range criteria now// range now need to be supported.
                            //
                            var enumName = Enum.GetName(argument.ArgumentType, argument.Value!);
                            if (enumName != null)
                            {
                                var getThreshold = matchAttribute.Select(c => c.ConstructorArguments).ToList()[1][1].Value?.ToString();                                                                
                                var convertToDecimal = Convert.ToDouble(getThreshold);
                                var getEnumToUse = Enum.Parse<OperatorEnum>(enumName, true);
                                var expressionType = OperatorConversion.GetExpressionType(getEnumToUse);
                                ParameterExpression parameter = Expression.Parameter(typeof(TItem), "c");
                                Expression memberExp = Expression.Property(parameter, eventArgs.propertyName);                                
                                // TotalPaid c => c.TotalPaid < 50
                                BinaryExpression paramExpression = Expression.MakeBinary(expressionType, memberExp, Expression.Constant(convertToDecimal,typeof(double)));
                                var exec = Expression.Lambda<Func<TItem, bool>>(paramExpression, parameter).Compile();
                                SortedItems = Items.Where(exec).AsQueryable();
                            }
                        }
                    }
                }

                if(getEnumMeta?.Name == "PaidStatus")
                {
                    //this expression tree logic is for paid and unpaid filtering.
                    ParameterExpression parameterExpression = Expression.Parameter(typeof(TItem), "c");
                    Expression equals =
                        Expression.Equal(Expression.Property(parameterExpression, eventArgs.propertyName),
                        Expression.Constant(eventArgs.SelectedEnum));

                    //expression, lambda will execute it,
                    var comp = Expression.Lambda<Func<TItem, bool>>(equals, parameterExpression).Compile();
                    SortedItems = Items.Where(comp).AsQueryable();
                }

                //apply logic for the payment type. 
                if(getEnumMeta?.Name == "PaymentType") {

                    //now execute the expression here
                    SortedItems = Items.AsQueryable().Where(eventArgs.Expression);
                }

                //can easily add more filters as well if need be.
            }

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
                SortedItems = Items.OrderByDescending(compileExpr!).AsQueryable();
            }
            else
            {
                if (column.SortBy != null)
                {
                    //need compile method to execute the func on the expression.
                    var expr = column.SortBy?.Compile();
                    SortedItems = Items.OrderBy(expr!).AsQueryable();
                    column.SortDescending = true;
                }
            }
        }

        private async Task HandleRowClick(TItem item, bool canClick)
        {
            if (canClick)
            {
                //invokes the subscribed callback.
                await RowClicked.InvokeAsync(item);
            }
        }
    }
}
