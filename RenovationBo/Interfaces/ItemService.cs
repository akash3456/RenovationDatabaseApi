using Microsoft.AspNetCore.Http.Features;
using PortableCode.Models;
using RenovationDatabaseApi.Models;

namespace RenovationBo.Interfaces
{
    public interface IItemService
    {
        //place bs logic in here which then raises the events. 
        Task<bool> AddItemAsync(Item request, CancellationToken cancellationToken);
        Task<ResultDto> GetRoomSpendSummary(int roomType);
        Task<bool> RemoveItemAsync(Guid Id);

        Task<bool> UpdateItemAsync(Item request, CancellationToken cancellationToken);

        //filter by room as a nullable param.
        Task<ResultDto> GetPaymentSummary(string handlerName, CancellationToken token, int? roomId = null);
    }
}
