using RenovationDatabaseApi.Models;

namespace RenovationWorker.Features.Contracts
{
    public sealed class AddContractOperation(HttpClient httpClient)
    {
        public async Task<bool> ExecuteAsync(Contract oContract, CancellationToken token = default) {

            //prepare the add contract logic here. 
            return false;

        }

    }
}
