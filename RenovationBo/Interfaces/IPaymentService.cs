using PortableCode.Models;
using RenovationDatabaseApi.Models;

namespace RenovationBo.Interfaces
{
    public interface IPaymentService
    {
        Task<bool> AddPaymentInfo(Payment request, CancellationToken cancellationToken);

        Task<bool> MarkLabourPaymentFullyPaid(string labourJobId, CancellationToken cancellationToken);

        Task<ResultDto> GetPaymentHistory(string labourJobId, CancellationToken cancellationToken);
    }
}
