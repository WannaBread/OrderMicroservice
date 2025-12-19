using Core.Abstractions.Services;
using Core.Models;
using Grpc.Core;
using Presentation.Grpc;
using Presentation.Mappers;

namespace Presentation.Services;

public class OrderGrpcService : OrderService.OrderServiceBase
{
    private readonly IOrderService _orderService;

    public OrderGrpcService(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public override async Task<CreateOrderReply> CreateOrder(
        CreateOrderRequest request,
        ServerCallContext context)
    {
        Order order = await _orderService.CreateOrderAsync(request.UserName);
        return new CreateOrderReply { OrderId = order.Id };
    }

    public override async Task<AddProductToOrderReply> AddProductToOrder(
        AddProductToOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.AddProductToOrderAsync(
            request.OrderId,
            request.ProductId,
            request.Quantity);

        return new AddProductToOrderReply();
    }

    public override async Task<DeleteProductFromOrderReply> DeleteProductFromOrder(
        DeleteProductFromOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.DeleteProductFromOrderAsync(
            request.OrderId,
            request.ProductId);

        return new DeleteProductFromOrderReply();
    }

    public override async Task<CancelOrderReply> CancelOrder(
        CancelOrderRequest request,
        ServerCallContext context)
    {
        await _orderService.CancelOrder(request.OrderId);
        return new CancelOrderReply();
    }

    public override async Task<GetOrderHistoryReply> GetOrderHistory(
        GetOrderHistoryRequest request,
        ServerCallContext context)
    {
        PagedResult<Core.Models.OrderHistoryItem> result = await _orderService.GetOrderHistoryAsync(
            request.OrderId,
            request.PageNumber,
            request.PageSize);

        var response = new GetOrderHistoryReply
        {
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
        };

        foreach (Core.Models.OrderHistoryItem item in result.Items)
        {
            response.Items.Add(OrderHistoryItemMapper.ToProto(item));
        }

        return response;
    }
}