using RenovationDatabaseApi.Models;

namespace RenovationBo.Interfaces
{
    public interface ISupplierService
    {
        Task<bool> AddSupplierAsync(Supplier supplier, CancellationToken cancellationToken);

        Task<bool> RemoveSupplierAsync(int supplierId);
    }
}
