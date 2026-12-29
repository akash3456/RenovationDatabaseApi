using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PortableCode.Models;
using RenovationDatabaseApi.Interfaces;
using RenovationDatabaseApi.Queries;

namespace RenovationDatabaseApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RenovationDatabaseController(ISQLCommandHandlerFactory sQLCommandHandler,
        ISQLQueryHandlerFactory sQLQueryHandlerFactory) : ControllerBase
    {
        //need controller entry points here for the DB
        private readonly ISQLCommandHandlerFactory _sQLCommandHandlerFactory = sQLCommandHandler;
        private readonly ISQLQueryHandlerFactory _sQLQueryHandlerFactory = sQLQueryHandlerFactory;

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CommandModel commandModel)
        {
            var getCommandHandler = _sQLCommandHandlerFactory.GetCommandHandler(commandModel.Name);
            if (getCommandHandler == null)
            {
                return NotFound();
            }
            else
            {
                var invokeCommand = await getCommandHandler.Handle(commandModel);

                return Ok(invokeCommand);
            }
        }

        [HttpGet("labour-job-exists")]
        public async Task<IActionResult> GetLabourJobExists(string labourJobId)
        {
            var getQueryHandler = _sQLQueryHandlerFactory.GetQueryHandler(nameof(LabourJobExistsQueryHandler));
            if (getQueryHandler == null)
            {
                return NotFound();
            }
            else
            {
                var invokeQuery = await getQueryHandler.Handle(new QueryModel
                {
                    QueryName = nameof(LabourJobExistsQueryHandler),
                    Keys = new Dictionary<string, string>
                    {
                        { "labourJobId",  labourJobId}
                    }
                });
                return Accepted(invokeQuery);
            }
        }


        [HttpGet("rooms/{roomId}/spend-summary")]
        public async Task<IActionResult> GetRoomSpendSummaryAsync(int roomId)
        {
            var getQueryHandler = _sQLQueryHandlerFactory.GetQueryHandler(nameof(GetRoomSpendSummaryQueryHandler));
            if (getQueryHandler == null)
            {
                return NotFound();
            }
            else
            {
                var invokeQuery = await getQueryHandler.Handle(new QueryModel
                {
                    QueryName = nameof(GetRoomSpendSummaryQueryHandler),
                    Keys = new Dictionary<string, string>
                    {
                        { "roomType", roomId.ToString() }
                    }
                });
                return Accepted(invokeQuery);
            }
        }

        [HttpGet("payment-summary")]
        public async Task<IActionResult> GetPaymentSummary(string HandlerName, int? RoomId = null)
        {
            var getQueryHandler = _sQLQueryHandlerFactory.GetQueryHandler(HandlerName);
            if (getQueryHandler == null)
            {
                return NotFound();
            }
            else
            {
                var dictionary = new Dictionary<string, string>();

                if (RoomId.HasValue)
                {
                    dictionary.Add("roomId", RoomId.Value.ToString());
                }

                var invokeQuery = await getQueryHandler.Handle(new QueryModel
                {
                    QueryName = HandlerName,
                    Keys = dictionary
                });

                if (invokeQuery == null)
                {
                    return NotFound();
                }

                return invokeQuery.IsSuccess ? Ok(invokeQuery) : StatusCode(500, invokeQuery);
            }
        }

        [HttpPut("update-labour-payment")]
        public async Task<IActionResult> UpdateLabourPaymentAsync([FromBody] CommandModel commandModel)
        {
            var getCommandHandler = _sQLCommandHandlerFactory.GetCommandHandler(commandModel.Name);
            if (getCommandHandler == null)
            {
                return NotFound();
            }
            else
            {
                var invokeCommand = await getCommandHandler.Handle(commandModel);
                return invokeCommand.IsSuccess ? Ok(invokeCommand) : StatusCode(500, invokeCommand);
            }
        }

        [HttpGet("payment-history")]
        public async Task<IActionResult> GetPaymentHistory(Guid LabourJobId)
        {
            var getQueryHandler = _sQLQueryHandlerFactory.GetQueryHandler(nameof(GetPaymentHistoryQueryHandler));
            if (getQueryHandler == null)
            {
                return NotFound();
            }
            else
            {
                var handleQuery = await getQueryHandler.Handle(new QueryModel
                {
                    QueryName = getQueryHandler.Name,
                    Keys = new Dictionary<string, string>
                    {
                        { "labourJobId", LabourJobId.ToString() }
                    }
                });

                return Ok(handleQuery);
            }
        }

        [HttpGet("get-contracts")]
        public async Task<IActionResult> GetContracts()
        {
            var getQueryHandler = _sQLQueryHandlerFactory.GetQueryHandler(nameof(GetContractsQueryHandler));
            if (getQueryHandler == null)
            {
                return NotFound();
            }
            else
            {
                var handle = await getQueryHandler.Handle(new QueryModel { QueryName = string.Empty });
                return Ok(handle);
            }

        }
    }
}
