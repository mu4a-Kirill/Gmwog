using Gmwog.Api.Data;
using Gmwog.Api.DTO;
using Gmwog.Api.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;

namespace Gmwog.Api.Services
{
    public sealed class OrderService
    {
        private readonly GmwogDbEntities _db;

        public OrderService(GmwogDbEntities db)
        {
            _db = db;
        }

        public List<OrderDto> GetHistory(int userId, string sort)
        {
            var query = _db.Orders
                .Include(order => order.User)
                .Include(order => order.OrderStatus)
                .Include(order => order.PickupPoint)
                .Include(order => order.OrderItems)
                .Where(order => order.UserId == userId);
            query = string.Equals(sort, "asc", StringComparison.OrdinalIgnoreCase)
                ? query.OrderBy(order => order.CreatedAt)
                : query.OrderByDescending(order => order.CreatedAt);
            return query.ToList().Select(OrderMapper.ToDto).ToList();
        }

        public OrderDto GetOrder(int userId, int orderId)
        {
            var order = _db.Orders
                .Include(item => item.User)
                .Include(item => item.OrderStatus)
                .Include(item => item.PickupPoint)
                .Include(item => item.OrderItems)
                .SingleOrDefault(item => item.OrderId == orderId && item.UserId == userId);
            if (order == null)
                throw new ApiException(HttpStatusCode.NotFound, "Заказ не найден.");
            return OrderMapper.ToDto(order);
        }

        public OrderDto CreateFromCart(int userId, CheckoutRequest request)
        {
            var cartItems = _db.CartItems.Include(item => item.Product)
                .Where(item => item.UserId == userId).ToList();
            if (cartItems.Count == 0)
                throw new ApiException(HttpStatusCode.BadRequest, "Корзина пуста.");
            var lines = cartItems.Select(item => new OrderLine
            {
                Product = item.Product,
                Quantity = item.Quantity
            }).ToList();
            return CreateOrder(userId, lines, request, true);
        }

        public OrderDto BuyNow(int userId, BuyNowRequest request)
        {
            if (request == null || request.Quantity <= 0)
                throw new ApiException(HttpStatusCode.BadRequest, "Количество должно быть больше нуля.");
            var product = _db.Products.SingleOrDefault(item => item.ProductId == request.ProductId);
            if (product == null)
                throw new ApiException(HttpStatusCode.NotFound, "Товар не найден.");
            var lines = new List<OrderLine>
            {
                new OrderLine { Product = product, Quantity = request.Quantity }
            };
            return CreateOrder(userId, lines, request, false);
        }

        private OrderDto CreateOrder(int userId, List<OrderLine> lines, CheckoutRequest request, bool clearCart)
        {
            if (request == null)
                throw new ApiException(HttpStatusCode.BadRequest, "Укажите способ получения заказа.");

            using (var transaction = _db.Database.BeginTransaction())
            {
                foreach (var line in lines)
                    _db.Entry(line.Product).Reload();

                if (lines.Any(line => !line.Product.IsAvailable || line.Product.StockQuantity < line.Quantity))
                    throw new ApiException(HttpStatusCode.Conflict, "Один или несколько товаров недоступны в нужном количестве.");

                var total = lines.Sum(line => line.Product.Price * line.Quantity);
                var method = (request.ReceivingMethod ?? string.Empty).Trim();
                PickupPoint pickupPoint = null;
                string deliveryAddress = null;

                if (string.Equals(method, "Delivery", StringComparison.OrdinalIgnoreCase))
                {
                    if (total <= 600m)
                        throw new ApiException(HttpStatusCode.BadRequest, "Доставка по адресу доступна только при сумме заказа больше 600 рублей.");
                    deliveryAddress = (request.DeliveryAddress ?? string.Empty).Trim();
                    if (deliveryAddress.Length == 0 || deliveryAddress.Length > 300)
                        throw new ApiException(HttpStatusCode.BadRequest, "Укажите адрес доставки длиной до 300 символов.");
                    method = "Delivery";
                }
                else if (string.Equals(method, "Pickup", StringComparison.OrdinalIgnoreCase))
                {
                    if (!request.PickupPointId.HasValue)
                        throw new ApiException(HttpStatusCode.BadRequest, "Выберите пункт выдачи.");
                    pickupPoint = _db.PickupPoints.SingleOrDefault(point =>
                        point.PickupPointId == request.PickupPointId.Value && point.IsActive);
                    if (pickupPoint == null)
                        throw new ApiException(HttpStatusCode.BadRequest, "Выбранный пункт выдачи недоступен.");
                    method = "Pickup";
                }
                else
                {
                    throw new ApiException(HttpStatusCode.BadRequest, "Способ получения должен быть Pickup или Delivery.");
                }

                foreach (var line in lines)
                {
                    var affected = _db.Database.ExecuteSqlCommand(
                        "UPDATE dbo.Products SET StockQuantity = StockQuantity - {0}, UpdatedAt = SYSUTCDATETIME() " +
                        "WHERE ProductId = {1} AND IsAvailable = 1 AND StockQuantity >= {0}",
                        line.Quantity, line.Product.ProductId);
                    if (affected != 1)
                        throw new ApiException(HttpStatusCode.Conflict, "Остатки товара изменились. Повторите оформление заказа.");
                }

                var status = _db.OrderStatuses.Single(item => item.Code == "Created");
                var order = new Order
                {
                    UserId = userId,
                    OrderStatusId = status.OrderStatusId,
                    OrderStatus = status,
                    CreatedAt = DateTime.UtcNow,
                    ReceivingMethod = method,
                    DeliveryAddress = deliveryAddress,
                    PickupPointId = pickupPoint == null ? (int?)null : pickupPoint.PickupPointId,
                    PickupPoint = pickupPoint,
                    TotalAmount = total
                };
                _db.Orders.Add(order);

                foreach (var line in lines)
                {
                    _db.OrderItems.Add(new OrderItem
                    {
                        Order = order,
                        ProductId = line.Product.ProductId,
                        ProductName = line.Product.Name,
                        Quantity = line.Quantity,
                        UnitPrice = line.Product.Price
                    });
                }

                if (clearCart)
                {
                    var cartItems = _db.CartItems.Where(item => item.UserId == userId).ToList();
                    _db.CartItems.RemoveRange(cartItems);
                }

                _db.SaveChanges();
                transaction.Commit();
                return GetOrder(userId, order.OrderId);
            }
        }

        private sealed class OrderLine
        {
            public Product Product { get; set; }
            public int Quantity { get; set; }
        }
    }

    internal static class OrderMapper
    {
        internal static OrderDto ToDto(Order order)
        {
            return new OrderDto
            {
                OrderId = order.OrderId,
                UserId = order.UserId,
                UserLogin = order.User == null ? null : order.User.Login,
                CreatedAt = order.CreatedAt,
                StatusCode = order.OrderStatus.Code,
                StatusName = order.OrderStatus.Name,
                ReceivingMethod = order.ReceivingMethod,
                DeliveryAddress = order.DeliveryAddress,
                PickupPointId = order.PickupPointId,
                PickupPointName = order.PickupPoint == null ? null : order.PickupPoint.Name,
                PickupPointAddress = order.PickupPoint == null ? null : order.PickupPoint.Address,
                TotalAmount = order.TotalAmount,
                Items = order.OrderItems.Select(item => new OrderItemDto
                {
                    OrderItemId = item.OrderItemId,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = item.UnitPrice * item.Quantity
                }).ToList()
            };
        }
    }
}
