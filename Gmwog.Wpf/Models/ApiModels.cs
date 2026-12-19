using System;
using System.Collections.Generic;

namespace Gmwog.Wpf.Models
{
    public sealed class RegisterRequest
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public sealed class LoginRequest
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }

    public sealed class UserDto
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string Role { get; set; }
    }

    public sealed class AuthResponse
    {
        public string AccessToken { get; set; }
        public string TokenType { get; set; }
        public int ExpiresIn { get; set; }
        public UserDto User { get; set; }
    }

    public sealed class CategoryDto
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public sealed class ProductDto
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int StockQuantity { get; set; }
        public int? UnitsPerPackage { get; set; }
        public bool IsAvailable { get; set; }
        public bool CanBuy { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public string Availability { get { return CanBuy ? "Доступен" : "Недоступен"; } }
    }

    public sealed class ReviewDto
    {
        public int ReviewId { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public string Login { get; set; }
        public byte Rating { get; set; }
        public string ReviewText { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public sealed class ReviewRequest
    {
        public byte Rating { get; set; }
        public string ReviewText { get; set; }
    }

    public sealed class CartItemRequest
    {
        public int Quantity { get; set; }
    }

    public sealed class CartItemDto
    {
        public ProductDto Product { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
    }

    public sealed class CartDto
    {
        public List<CartItemDto> Items { get; set; }
        public decimal TotalAmount { get; set; }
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

    public sealed class PickupPointDto
    {
        public int PickupPointId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public string DisplayName { get { return Name + " — " + Address; } }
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
        public string Destination
        {
            get { return ReceivingMethod == "Delivery" ? DeliveryAddress : PickupPointAddress; }
        }
    }

    public sealed class OrderStatusDto
    {
        public int OrderStatusId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public sealed class SaveProductRequest
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public int StockQuantity { get; set; }
        public int? UnitsPerPackage { get; set; }
        public bool IsAvailable { get; set; }
    }

    public sealed class SaveCategoryRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public sealed class SavePickupPointRequest
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class UpdateOrderStatusRequest
    {
        public int OrderStatusId { get; set; }
    }
}
