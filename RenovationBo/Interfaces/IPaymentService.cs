using RenovationDatabaseApi.Models;

namespace RenovationBo.Interfaces
{
    public interface IPaymentService
    {
        Task<bool> AddPaymentInfo(Payment request, CancellationToken cancellationToken);

        Task<bool> MarkLabourPaymentFullyPaid(string labourJobId, CancellationToken cancellationToken);
    }
}
