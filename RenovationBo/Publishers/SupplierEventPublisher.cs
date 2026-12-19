using PortableCode.Interfaces;
using PortableCode.Models;
using RenovationBo.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationBo.Publishers
{
    public class SupplierEventPublisher : ISupplierEventPublisher
    {
        private readonly HttpClient oClient;
        public SupplierEventPublisher(HttpClient http) 
        {  
            this.oClient = http;
        }
        public Task PublishEventAsync(EventModel eventModel, 
            Supplier supplier, 
            CancellationToken cancellation)
        {
            //make it quick and simpple to add supplier. 
            return null;
        }
    }
}
