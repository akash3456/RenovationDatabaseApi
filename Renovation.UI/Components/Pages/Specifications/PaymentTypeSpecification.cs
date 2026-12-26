using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Components.Pages.Models.Enums;
using Renovation.UI.Components.Pages.Specifications.Interfaces;
using System.Linq.Expressions;

namespace Renovation.UI.Components.Pages.Specifications
{
    public class PaymentTypeSpecification : ISpecification<ItemListViewModel>
    {
        private readonly PaymentType paymentType;

        public PaymentTypeSpecification(PaymentType PaymentType)
        {
            this.paymentType = PaymentType;
        }

        public string SpecificationName => nameof(PaymentTypeSpecification);

        public Expression<Func<ItemListViewModel, bool>> ToExpression()
        {
            if (paymentType == PaymentType.Labour)
                return (item => item.PaymentType == PaymentType.Labour);
            else
                return (item => item.PaymentType == PaymentType.Material);
        }
    }
}
