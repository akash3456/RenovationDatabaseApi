using Dapper;
using PortableCode.Models;
using PortableCode.Static;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Interfaces;
using RenovationDatabaseApi.Models;
using System.Data;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RenovationDatabaseApi.Queries
{
    public class GetPaymentSummariesQueryHandler(RenovationDbContext Db) : ISQLQueryHandler
    {
        private readonly RenovationDbContext _dbContext = Db;
        public string Name { get; set; } = nameof(GetPaymentSummariesQueryHandler);
        public DateTime QueryDate { get; set; } = DateTime.UtcNow;

        public async Task<ResultDto> Handle(QueryModel queryModel)
        {
            using var connection = _dbContext.CreateConnection();
            var dictionaryCollection = new Dictionary<string, QueryModel>();
            int? RoomId = null;
            try
            {
                if (queryModel.Keys.TryGetValue("roomId", out var roomIdText))
                {
                    if (!int.TryParse(roomIdText, out var parsedRoom))
                    {
                        throw new ArgumentException("must be valid integer");
                    }
                    RoomId = parsedRoom;
                }

                var executeQuery = await connection.QueryAsync<PaymentSummary>(PortableCode.Static.SqlQuery.GetPaymentSummaries, new { RoomId }, commandType: CommandType.StoredProcedure);
                foreach (var paymentSummary in executeQuery)
                {
                    var key = (paymentSummary.ItemId, paymentSummary.LabourJobId, paymentSummary.ContractId) switch
                    {
                        (_, null, null) => paymentSummary.ItemId.ToString(),
                        (null, _, null) => paymentSummary.LabourJobId.ToString(),
                        (null, null, _) => paymentSummary.ContractId.ToString(),
                        _ => throw new NotImplementedException()
                    };

                    var paymentSummaryQueryModel = new QueryModel
                    {
                        QueryName = SqlQuery.GetPaymentSummaries,
                        QueryDate = DateTime.UtcNow,
                        Keys = new Dictionary<string, string>
                    {
                         { "description", paymentSummary.Description },
                         { "roomType", paymentSummary.RoomType.ToString() },
                         { "itemTotal", paymentSummary.ItemTotal.ToString() },
                         { "paymentType",  paymentSummary.paymentType },
                         { "totalPaid", paymentSummary.TotalPaid.ToString() },
                         { "lastPaymentDate", paymentSummary.LastPaymentDate.ToString() },
                         { "fullyPaid", paymentSummary.FullyPaid?.ToString() ?? string.Empty },
                         { (paymentSummary.ItemId,paymentSummary.LabourJobId,paymentSummary.ContractId) switch
                        {
                            (_,null,null) => "itemId",
                            (null,_,null) => "labourJobId",
                            (null,null,_) => "contractId"
                        },
                        (paymentSummary.ItemId,paymentSummary.LabourJobId,paymentSummary.ContractId) switch
                        {
                            (_,null,null) => paymentSummary.ItemId.Value.ToString(),
                            (null,_,null) => paymentSummary.LabourJobId.Value.ToString(),
                            (null,null,_) => paymentSummary.ContractId.Value.ToString(),
                            _ => throw new NotImplementedException(), }}
                    }
                    };

                    if (paymentSummary.AgreedCost.HasValue)
                    {
                        paymentSummaryQueryModel.Keys.Add("agreedCost", paymentSummary.AgreedCost.Value.ToString());
                    }

                    if (key == null)
                    {
                        throw new InvalidOperationException("Key cannot be null");
                    }
                    dictionaryCollection.Add(key.ToString(), paymentSummaryQueryModel);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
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
                Message = "Payment Summaries Found"
            } :
            new ResultDto
            {
                IsSuccess = true,
                Message = "No Payment Summaries Found"
            };
        }
    }
}
