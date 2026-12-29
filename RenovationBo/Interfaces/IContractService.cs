using PortableCode.Models;
using RenovationDatabaseApi.Models;

namespace RenovationBo.Interfaces
{
    public interface IContractService
    {
        //experiment with funcs now.
        Task<Func<bool>> AddContract(Contract contract, CancellationToken cancellationToken);

        Task<ResultDto> GetContractsAsync(CancellationToken token);
    }
}
