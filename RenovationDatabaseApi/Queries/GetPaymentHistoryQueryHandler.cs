using Dapper;
using Microsoft.Data.SqlClient;
using PortableCode.Models;
using PortableCode.Static;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationDatabaseApi.Queries
{
    public class GetPaymentHistoryQueryHandler(RenovationDbContext _context) : ISQLQueryHandler
    {
        public string Name { get; set; } = nameof(GetPaymentHistoryQueryHandler);
        public DateTime QueryDate { get; set; } = DateTime.Now;

        public async Task<ResultDto> Handle(QueryModel queryModel)
        {
            var dictionaryCollection = new Dictionary<string, QueryModel>();
            using var connection = _context.CreateConnection();
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@LabourJobId", queryModel.Keys["labourJobId"]);
                var query = await connection.QueryAsync<PaymentHistoryDto>(SqlQuery.GetPaymentHistory, parameters);
                foreach (var paymentSummary in query)
                {
                    var queryRep = new QueryModel
                    {
                        QueryName = "GetPaymentHistory",
                        QueryDate = DateTime.Now,
                        Keys = new Dictionary<string, string>
                    {
                        { "description", paymentSummary.Description },
                        { "roomType", paymentSummary.RoomId.ToString() },
                        { "paymentId", paymentSummary.Id.ToString() },
                        { "fullyPaid", paymentSummary.FullyPaid.ToString() },
                        { "createdAt", paymentSummary.CreatedAt.ToString() },
                        { "paymentType", paymentSummary.PaymentType.ToString() },
                        { "paidToWhom", paymentSummary.PaidToWhom.ToString() },
                        { "amountPaid", paymentSummary.AmountPaid.ToString() },
                        { "paymentDate", paymentSummary.PaymentDate.ToString() }
                    }
                    };

                    if (!string.IsNullOrEmpty(paymentSummary.LabourJobId.ToString()))
                    {
                        queryRep.Keys.Add("labourJobId", paymentSummary.LabourJobId.ToString());
                    }

                    if (!string.IsNullOrEmpty(paymentSummary.ItemId.ToString()))
                    {
                        queryRep.Keys.Add("itemId", paymentSummary.ItemId.ToString());
                    }
                    dictionaryCollection.Add(paymentSummary.Id.ToString(), queryRep);
                }
            }
            catch (Exception ex)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
            return dictionaryCollection.Count > 0 ? new ResultDto
            {
                IsSuccess = true,
                resultSet = dictionaryCollection,
                Message = "Payment History Found"
            } : new ResultDto
            {
                IsSuccess = true,
                Message = "No Payment Summaries Found"
            };
        }
    }
}
