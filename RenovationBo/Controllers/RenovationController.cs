using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PortableCode.Models;
using RenovationBo.Interfaces;
using RenovationDatabaseApi.Models;

namespace RenovationBo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RenovationController(IItemService itemService,
        IPaymentService paymentService,
        IContractService contractService) : ControllerBase
    {
        private readonly IItemService _itemService = itemService;
        private readonly IPaymentService _paymentService = paymentService;
        private readonly IContractService _contractService = contractService;

        [HttpPost("add-item")]
        public async Task<IActionResult> AddItemAsync(
            [FromBody] RenovationDatabaseApi.Models.Item request,
            CancellationToken cancellationToken)
        {
            if (request == null)
                return BadRequest("Item request cannot be null.");
            bool result = await _itemService.AddItemAsync(request, cancellationToken);
            if (result)
                return Ok("Item added successfully.");
            else
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to add item.");
        }

        [HttpPost("add-contract")]
        public async Task<IActionResult> AddContractAsync([FromBody] Contract request,
            CancellationToken cancellationToken)
        {
            if (request == null)
                return BadRequest("Contract request cannot be null");

            var result = await _contractService.AddContract(request, cancellationToken);

            if (result.Invoke())
                return Ok();
            return BadRequest();
        }

        [HttpPost("add-payment")]
        public async Task<IActionResult> AddPaymentAsync([FromBody] RenovationDatabaseApi.Models.Payment request, CancellationToken cancellationToken)
        {
            if (request == null)
                return BadRequest("Payment cannot be null");
            bool result = await _paymentService.AddPaymentInfo(request, cancellationToken);
            if (result)
                return Ok("Payment recorded successfully");
            else
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to add payment.");
        }

        [HttpDelete("remove-item")]
        public Task<IActionResult> Remove(Guid Id)
        {
            return null;
        }

        [HttpGet("rooms/{roomId}/spend-summary")]
        public async Task<IActionResult> GetRoomSpendSummary(int roomId)
        {
            var items = await _itemService.GetRoomSpendSummary(roomId);
            if (items != null)
                return Ok(items);
            else
                return NotFound("No items found for the specified room type.");
        }

        [HttpGet("payment-summary")]
        public async Task<IActionResult> GetPaymentSummary(CancellationToken cancellationToken, [FromQuery] int? RoomId = null)
        {
            //action to return products and the totals of those products and the payment
            var paymentItems = await _itemService.GetPaymentSummary(CommandName.GetPaymentSummariesQueryHandler, cancellationToken, RoomId);
            if (paymentItems != null)
                return Ok(paymentItems);
            else
                return BadRequest("Failed to get payment summaries. ");
        }

        [HttpPut("mark-as-paid")]
        public async Task<IActionResult> MarkAsPaid([FromBody] RenovationDatabaseApi.Models.LabourJob request, CancellationToken cancellationToken)
        {
            if (request == null)
                return BadRequest("Labour Job cannot be null");
            bool result = await _paymentService.MarkLabourPaymentFullyPaid(request.Id.ToString(), cancellationToken);
            if (result)
                return Ok("Labour Job marked as Fully Paid");
            else
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to mark Labour Job as Fully Paid.");
        }

        //need a payment history endpoint here to wire it up. 
        [HttpGet("get-payment-history")]
        public async Task<IActionResult> PaymentHistory(Guid LabourJobId, CancellationToken cancellationToken)
        {
            var result = await _paymentService.GetPaymentHistory(LabourJobId.ToString(), cancellationToken);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            else
                return StatusCode(StatusCodes.Status500InternalServerError);
        }

        [HttpGet("get-contract-summaries")]
        public async Task<IActionResult> ContractSummary(CancellationToken token)
        {
            var result = await _contractService.GetContractsAsync(token);
            return Ok(result);
        }
    }
}
