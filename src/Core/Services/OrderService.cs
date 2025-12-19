using Core.Abstractions.Kafka;
using Core.Abstractions.Repositories;
using Core.Abstractions.Services;
using Core.Models;
using Core.Models.Filters;
using Core.Models.OrderHistoryItemPayloads;
using System.Transactions;

namespace Core.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IOrderHistoryRepository _orderHistoryRepository;
    private readonly IOrderEventPublisher _eventPublisher;

    public OrderService(
        IOrderRepository orderRepository,
        IOrderItemRepository orderItemRepository,
        IOrderHistoryRepository orderHistoryRepository,
        IOrderEventPublisher eventPublisher)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _orderHistoryRepository = orderHistoryRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task<Order> CreateOrderAsync(string userName)
    {
        Order order;

        using (var transaction = new TransactionScope(
                   TransactionScopeOption.Required,
                   new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
                   TransactionScopeAsyncFlowOption.Enabled))
        {
            DateTime orderCreatedAt = DateTime.UtcNow;
            long id = await _orderRepository.AddOrder(new Order(0, OrderState.Created, orderCreatedAt, userName));

            await _orderHistoryRepository.AddOrderHistoryItem(new OrderHistoryItem(
                0,
                id,
                orderCreatedAt,
                OrderHistoryItemKind.Created,
                new OrderCreatedPayload(orderCreatedAt, userName)));

            order = new Order(id, OrderState.Created, orderCreatedAt, userName);
            transaction.Complete();
        }

        await _eventPublisher.PublishOrderCreatedAsync(order);

        return order;
    }

    public async Task AddProductToOrderAsync(long orderId, long productId, int quantity)
    {
        using var transaction = new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);

        Order order = await _orderRepository.FindOrderById(orderId);
        if (order.State == OrderState.Created)
        {
            await _orderItemRepository.AddOrderItem(new OrderItem(0, orderId, productId, quantity, false));
            await _orderHistoryRepository.AddOrderHistoryItem(
                new OrderHistoryItem(
                    0,
                    orderId,
                    DateTime.UtcNow,
                    OrderHistoryItemKind.ItemAdded,
                    new ItemAddedPayload(productId, quantity)));
        }

        transaction.Complete();
    }

    public async Task DeleteProductFromOrderAsync(long orderId, long productId)
    {
        using var transaction = new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);

        Order order = await _orderRepository.FindOrderById(orderId);
        if (order.State == OrderState.Created)
        {
            await _orderItemRepository.DeleteOrderItem(orderId, productId);
            await _orderHistoryRepository.AddOrderHistoryItem(
                new OrderHistoryItem(
                    0,
                    orderId,
                    DateTime.UtcNow,
                    OrderHistoryItemKind.ItemRemoved,
                    new ItemRemovedPayload(productId)));
        }

        transaction.Complete();
    }

    public async Task ProcessOrder(long orderId, string processMessage)
    {
        using var transaction = new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);
        Order order = await _orderRepository.FindOrderById(orderId);
        if (order.State != OrderState.Processing)
        {
            await _orderRepository.ChangeOrderStatus(orderId, OrderState.Processing);
            await _orderHistoryRepository.AddOrderHistoryItem(
                new OrderHistoryItem(
                    0,
                    orderId,
                    DateTime.UtcNow,
                    OrderHistoryItemKind.StateChanged,
                    new StateChangedPayload(order.State, OrderState.Processing)));
        }

        await _orderHistoryRepository.AddOrderHistoryItem(
            new OrderHistoryItem(
                0,
                orderId,
                DateTime.UtcNow,
                OrderHistoryItemKind.StateChangedInProcess,
                new StateChangedInProcessPayload(processMessage)));
        transaction.Complete();
    }

    public async Task CompleteOrder(long orderId)
    {
        using var transaction = new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);

        Order order = await _orderRepository.FindOrderById(orderId);
        await _orderRepository.ChangeOrderStatus(orderId, OrderState.Completed);
        await _orderHistoryRepository.AddOrderHistoryItem(
            new OrderHistoryItem(
                0,
                orderId,
                DateTime.UtcNow,
                OrderHistoryItemKind.StateChanged,
                new StateChangedPayload(order.State, OrderState.Completed)));
        transaction.Complete();
    }

    public async Task CancelOrder(long orderId)
    {
        using var transaction = new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);

        Order order = await _orderRepository.FindOrderById(orderId);

        if (order.State != OrderState.Created)
        {
            throw new Exception(
                "You can't cancel order this order. It has the status \""
                + order.State + '\"');
        }

        await _orderRepository.ChangeOrderStatus(orderId, OrderState.Cancelled);
        await _orderHistoryRepository.AddOrderHistoryItem(
            new OrderHistoryItem(
                0,
                orderId,
                DateTime.UtcNow,
                OrderHistoryItemKind.StateChanged,
                new StateChangedPayload(order.State, OrderState.Cancelled)));
        transaction.Complete();
    }

    public async Task ForceCancelOrder(long orderId)
    {
        using var transaction = new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);

        Order order = await _orderRepository.FindOrderById(orderId);

        await _orderRepository.ChangeOrderStatus(orderId, OrderState.Cancelled);
        await _orderHistoryRepository.AddOrderHistoryItem(
            new OrderHistoryItem(
                0,
                orderId,
                DateTime.UtcNow,
                OrderHistoryItemKind.StateChanged,
                new StateChangedPayload(order.State, OrderState.Cancelled)));
        transaction.Complete();
    }

    public async Task<PagedResult<OrderHistoryItem>> GetOrderHistoryAsync(long orderId, int pageNumber, int pageSize)
    {
        return await _orderHistoryRepository.SearchOrderHistoryAsync(
            new OrderHistoryFilter { OrderIds = [orderId] },
            new PageRequest(pageNumber, pageSize));
    }
}