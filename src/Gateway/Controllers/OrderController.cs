using Gateway.Mappers;
using Gateway.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Presentation.Grpc;

namespace Gateway.Controllers;

[ApiController]
[Route("orders")]
public class OrderController : ControllerBase
{
    private readonly OrderService.OrderServiceClient _orderServiceClient;

    public OrderController(OrderService.OrderServiceClient orderServiceClient)
    {
        _orderServiceClient = orderServiceClient;
    }

    [HttpPost]
    [ProducesResponseType(typeof(long), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<long>> CreateOrder([FromBody] OrderDto order)
    {
        CreateOrderReply? response = await _orderServiceClient.CreateOrderAsync(
            new CreateOrderRequest
            {
                UserName = order.OrderCreatedBy,
            });
        return CreatedAtAction(nameof(CreateOrder), response.OrderId);
    }

    [HttpPost("{orderId}/products")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddProductToOrder(
        [FromRoute] long orderId,
        [FromBody] AddProductToOrderRequest request)
    {
        await _orderServiceClient.AddProductToOrderAsync(
            new AddProductToOrderRequest
            {
                OrderId = orderId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
            });
        return NoContent();
    }

    [HttpDelete("{orderId}/products/{productId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteProductFromOrder(
        [FromRoute] long orderId,
        [FromRoute] long productId)
    {
        await _orderServiceClient.DeleteProductFromOrderAsync(
            new DeleteProductFromOrderRequest
            {
                OrderId = orderId,
                ProductId = productId,
            });
        return NoContent();
    }

    [HttpPost("{orderId}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CancelOrder([FromRoute] long orderId)
    {
        await _orderServiceClient.CancelOrderAsync(
            new CancelOrderRequest
            {
                OrderId = orderId,
            });
        return NoContent();
    }

    [HttpGet("{orderId}/history")]
    [ProducesResponseType(typeof(OrderHistoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<OrderHistoryResponse>> GetOrderHistory(
        [FromRoute] long orderId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        GetOrderHistoryReply history = await _orderServiceClient.GetOrderHistoryAsync(
            new GetOrderHistoryRequest
            {
                OrderId = orderId,
                PageNumber = pageNumber,
                PageSize = pageSize,
            });
        return Ok(history.ToDomain());
    }
}