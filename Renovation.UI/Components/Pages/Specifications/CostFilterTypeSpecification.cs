using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Components.Pages.Models.Enums;
using Renovation.UI.Components.Pages.Specifications.Interfaces;
using System.Linq.Expressions;

namespace Renovation.UI.Components.Pages.Specifications
{
    public class CostFilterTypeSpecification : ISpecification<ItemListViewModel>
    {
        private readonly CostFilters costFilters;

        public CostFilterTypeSpecification(CostFilters CostFilters)
        {
            this.costFilters = CostFilters;
        }

        public string SpecificationName => nameof(CostFilterTypeSpecification);

        //use the specification pattern to actually assemble the expression.

        public Expression<Func<ItemListViewModel, bool>> ToExpression()
        {
            return costFilters switch
            {
                CostFilters.LessThan50 => c => c.TotalPaid < 50,
                CostFilters.HundredToUnder500 => c => c.TotalPaid > 100 && c.TotalPaid <= 500,
                CostFilters.FiftyToUnder100 => c => c.TotalPaid > 50 && c.TotalPaid <= 100
            };
        }
    }
}
