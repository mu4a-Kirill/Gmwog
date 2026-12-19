using System;
using System.Collections.Generic;

namespace Gmwog.Api.DTO
{
    public sealed class PickupPointDto
    {
        public int PickupPointId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
    }

    public class CheckoutRequest
    {
        public string ReceivingMethod { get; set; }
        public string DeliveryAddress { get; set; }
        public int? PickupPointId { get; set; }
    }

    public sealed class BuyNowRequest : CheckoutRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public sealed class OrderItemDto
    {
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public sealed class OrderDto
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public string UserLogin { get; set; }
        public DateTime CreatedAt { get; set; }
        public string StatusCode { get; set; }
        public string StatusName { get; set; }
        public string ReceivingMethod { get; set; }
        public string DeliveryAddress { get; set; }
        public int? PickupPointId { get; set; }
        public string PickupPointName { get; set; }
        public string PickupPointAddress { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

    public sealed class OrderStatusDto
    {
        public int OrderStatusId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
