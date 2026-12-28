using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Components.Pages.Models.Enums;
using Renovation.UI.Components.Pages.Specifications.Interfaces;
using System.Linq.Expressions;

namespace Renovation.UI.Components.Pages.Specifications
{
    public class PaidStatusTypeSpecification : ISpecification<ItemListViewModel>
    {
        private readonly PaidStatus _paidStatus;
        public PaidStatusTypeSpecification(PaidStatus PaidStatus)
        {
            _paidStatus = PaidStatus;
        }

        public string SpecificationName => nameof(PaidStatusTypeSpecification);

        public Expression<Func<ItemListViewModel, bool>> ToExpression()
        {
            return _paidStatus switch
            {
                PaidStatus.All => item => item.IsFullyPaid == true || !item.IsFullyPaid,
                PaidStatus.Paid => c => c.IsFullyPaid,
                PaidStatus.Unpaid => c => !c.IsFullyPaid,
            };
        }
    }
}
