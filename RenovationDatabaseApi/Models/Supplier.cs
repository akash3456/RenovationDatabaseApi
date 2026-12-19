using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace RenovationDatabaseApi.Models
{
    public class Supplier
    {
        public Supplier() { }

        public int SupplierId { get; set; }

        public string SupplierName { get; set; }

        public bool SupplierUsed { get; set; }

        public DateTime Created { get; set; }
    }
}
