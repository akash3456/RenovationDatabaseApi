namespace RenovationDatabaseApi.Models
{
    public class HouseRoom
    {
        public Guid Id { get; set; }

        public string roomName { get; set; }

        public DateTime dateStarted { get; set; }

        public DateTime dateCompleted { get; set; }

        //includes the labour
        public double totalCost { get; set; }

        //need to find from receipts and invoices. 
        public double labourCost { get; set; }
    }
}
