using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using StockHold.Application.Inventory.Queries.GetStockAvailability;

namespace StockHold.Api.Controllers;



[ApiController]
[Route("api/v1/inventory")]
public sealed class InventoryController : ControllerBase
{
    private readonly GetStockAvailabilityHandler _handler;

    public InventoryController(
        GetStockAvailabilityHandler handler)
    {
        _handler = handler;
    }

    [HttpGet("availability")]
    public async Task<ActionResult<StockAvailabilityResponse>>
        GetAvailability(
        [FromQuery] long warehouseId,
        [FromQuery] long productId,
        CancellationToken cancellationToken)
    {
        if (warehouseId <= 0 || productId <= 0)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid Request",
                Detail = "warehouse and ProductId must be grater than zero."
            });
        }

        var query = new GetStockAvailabilityQuery(warehouseId, productId);

        var result = await _handler.HandleAsync(query, cancellationToken);

        if(result is null)
        {
            return NotFound(new ProblemDetails
                {
                Status = StatusCodes.Status404NotFound,
                    Title = "Stock Not Found",
                    Detail = "The Requested stock record is unavailable."

            });
        }
        return Ok(result);

    }
        
        

  
}

