using RenovationBo.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationBo.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly HttpClient httpClient;
        public SupplierService(HttpClient httpClient) {
        
            this.httpClient = httpClient;
        }

        public Task<bool> AddSupplierAsync(Supplier supplier, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RemoveSupplierAsync(int supplierId)
        {
            throw new NotImplementedException();
        }
    }
}
