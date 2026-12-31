using PortableCode.Models;
using RenovationBo.Interfaces;
using RenovationDatabaseApi.Models;
using System.Threading.Tasks;

namespace RenovationBo.Services
{
    public class ContractService(HttpClient oClient,
        IContractCreatedEventPublisher _eventPublisher) : IContractService
    {

        public async Task<Func<bool>> AddContract(Contract contract, CancellationToken oCancellationToken)
        {
            var createEventModel = new EventModel
            {
                Keys = new Dictionary<string, string>
                {
                    { "id", contract.ContractId.ToString()  },
                    { "description", contract.Description },
                    { "agreedContractPrice", contract.AgreedContractPrice.ToString() },
                    { "contractDate", contract.ContractDate.ToString() },
                }
            };

            bool succeeded = false;
            try
            {
                await _eventPublisher.PublishEventAsync(createEventModel, oCancellationToken);
                succeeded = true;
            }
            catch
            {
                throw;
            }
            return () => succeeded;
        }

        public async Task<ResultDto> GetContractsAsync(CancellationToken token)
        {
            var response = await oClient.GetAsync($"{oClient.BaseAddress}get-contracts",token);
            response.EnsureSuccessStatusCode();
            var readContent = await response.Content.ReadFromJsonAsync<ResultDto>(token);
            return readContent ?? throw new NullReferenceException();
        }
    }
}
