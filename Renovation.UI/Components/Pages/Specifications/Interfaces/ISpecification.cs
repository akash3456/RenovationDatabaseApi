using System.Linq.Expressions;

namespace Renovation.UI.Components.Pages.Specifications.Interfaces
{
    public interface ISpecification<TItem>
    {
        string SpecificationName { get; }

        Expression<Func<TItem, bool>> ToExpression();
    }
}
